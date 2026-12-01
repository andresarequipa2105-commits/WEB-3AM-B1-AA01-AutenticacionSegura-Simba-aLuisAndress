using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MantenimientosDeAutos.Data;
using MantenimientosDeAutos.Data.Entities;
using MantenimientosDeAutos.Models.ViewModels;
using MantenimientosDeAutos.Services.Interfaces;

namespace MantenimientosDeAutos.Controllers
{
    [Authorize(Roles = "Cliente,Administrador")]
    public class ClientController : Controller
    {
        private readonly IUserService _userService;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<ClientController> _logger;

        public ClientController(
            IUserService userService, 
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            ILogger<ClientController> logger)
        {
            _userService = userService;
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return NotFound("Usuario no encontrado.");
            }

            var profile = await _userService.GetProfileAsync(userId) ?? new ProfileViewModel();

            var vehiculos = await _context.Vehiculos
                .Where(v => v.UserId == userId)
                .OrderByDescending(v => v.FechaRegistro)
                .ToListAsync();

            var ordenes = await _context.OrdenesMantenimiento
                .Where(o => o.UserId == userId || o.ClienteCorreo == user.Email)
                .OrderByDescending(o => o.FechaIngreso)
                .ToListAsync();

            var model = new ClientDashboardViewModel
            {
                Profile = profile,
                Vehiculos = vehiculos,
                Ordenes = ordenes
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegistrarVehiculo(Vehiculo model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            if (string.IsNullOrWhiteSpace(model.Placa) || string.IsNullOrWhiteSpace(model.Marca) || string.IsNullOrWhiteSpace(model.Modelo))
            {
                TempData["ErrorMessage"] = "Por favor complete los campos obligatorios del vehículo (Placa, Marca, Modelo).";
                return RedirectToAction(nameof(Index));
            }

            // Normalizar placa a mayúsculas
            model.Placa = model.Placa.Trim().ToUpper();
            model.UserId = userId;
            model.FechaRegistro = DateTime.UtcNow;

            _context.Vehiculos.Add(model);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Vehículo {model.Marca} {model.Modelo} [{model.Placa}] registrado exitosamente en su cuenta.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ActualizarPerfil(string nombreCompleto, string? telefono, string? nuevaClave)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return NotFound();
            }

            user.NombreCompleto = nombreCompleto.Trim();
            user.Telefono = telefono?.Trim();

            var updateResult = await _userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
            {
                TempData["ErrorMessage"] = "Error al actualizar la información personal.";
                return RedirectToAction(nameof(Index));
            }

            // Si el usuario especificó una nueva contraseña
            if (!string.IsNullOrWhiteSpace(nuevaClave))
            {
                if (nuevaClave.Length < 6)
                {
                    TempData["ErrorMessage"] = "La nueva contraseña debe tener al menos 6 caracteres.";
                    return RedirectToAction(nameof(Index));
                }

                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var passResult = await _userManager.ResetPasswordAsync(user, token, nuevaClave);
                if (!passResult.Succeeded)
                {
                    TempData["ErrorMessage"] = "No se pudo actualizar la contraseña. Verifique que cumpla las políticas.";
                    return RedirectToAction(nameof(Index));
                }
            }

            TempData["SuccessMessage"] = "Información de perfil actualizada exitosamente.";
            return RedirectToAction(nameof(Index));
        }
    }
}
