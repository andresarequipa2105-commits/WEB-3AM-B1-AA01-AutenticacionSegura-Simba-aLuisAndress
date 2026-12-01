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
    [Authorize(Roles = "Administrador")]
    public class AdminController : Controller
    {
        private readonly IUserService _userService;
        private readonly IAuthService _authService;
        private readonly ApplicationDbContext _context;
        private readonly ILogger<AdminController> _logger;

        public AdminController(
            IUserService userService, 
            IAuthService authService,
            ApplicationDbContext context,
            ILogger<AdminController> logger)
        {
            _userService = userService;
            _authService = authService;
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var users = await _userService.GetAllUsersAsync();
            var ordenes = await _context.OrdenesMantenimiento
                .Include(o => o.Vehiculo)
                .OrderByDescending(o => o.FechaIngreso)
                .ToListAsync();

            var totalVehiculos = await _context.Vehiculos.CountAsync();

            var model = new AdminDashboardViewModel
            {
                Usuarios = users,
                Ordenes = ordenes,
                TotalUsuarios = users.Count,
                UsuariosActivos = users.Count(u => u.EstaActivo),
                UsuariosInactivos = users.Count(u => !u.EstaActivo),
                TotalAdmins = users.Count(u => u.Rol == "Administrador"),
                TotalClientes = users.Count(u => u.Rol == "Cliente"),
                TotalVehiculos = totalVehiculos,
                TotalOrdenes = ordenes.Count,
                OrdenesPendientes = ordenes.Count(o => o.Estado == "Pendiente"),
                OrdenesProceso = ordenes.Count(o => o.Estado == "En Proceso" || o.Estado == "En proceso"),
                OrdenesFinalizadas = ordenes.Count(o => o.Estado == "Finalizado")
            };

            return View(model);
        }

        #region CRUD Usuarios

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(string id)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var (success, errorMessage) = await _userService.ToggleUserStatusAsync(currentUserId, id);

            if (!success)
            {
                TempData["ErrorMessage"] = errorMessage;
            }
            else
            {
                TempData["SuccessMessage"] = "Estado de acceso del usuario actualizado exitosamente.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeRole(string id, string newRole)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var (success, errorMessage) = await _userService.ChangeUserRoleAsync(currentUserId, id, newRole);

            if (!success)
            {
                TempData["ErrorMessage"] = errorMessage;
            }
            else
            {
                TempData["SuccessMessage"] = $"Rol de usuario actualizado a {newRole} exitosamente.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CrearClienteManual(string nombreCompleto, string cedula, string telefono, string email, string password)
        {
            var registerModel = new RegisterViewModel
            {
                NombreCompleto = nombreCompleto,
                Cedula = cedula,
                Telefono = telefono,
                Email = email,
                Password = password,
                ConfirmPassword = password
            };

            var (success, errorMessage) = await _authService.RegisterAsync(registerModel);
            if (!success)
            {
                TempData["ErrorMessage"] = errorMessage ?? "No se pudo crear el cliente.";
            }
            else
            {
                TempData["SuccessMessage"] = $"Cliente {nombreCompleto} registrado correctamente con rol Cliente.";
            }

            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region CRUD Órdenes de Mantenimiento

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ActualizarOrden(int id, string nuevoEstado, string? observaciones)
        {
            var orden = await _context.OrdenesMantenimiento.FindAsync(id);
            if (orden == null)
            {
                TempData["ErrorMessage"] = "La orden especificada no fue encontrada.";
                return RedirectToAction(nameof(Index));
            }

            orden.Estado = nuevoEstado;
            if (!string.IsNullOrWhiteSpace(observaciones))
            {
                orden.ObservacionesTaller = observaciones;
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Orden #{orden.CodigoOrden} actualizada a estado '{nuevoEstado}' correctamente.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EmitirPresupuesto(int id, decimal manoObra, decimal repuestos, string? detalle)
        {
            var orden = await _context.OrdenesMantenimiento.FindAsync(id);
            if (orden == null)
            {
                TempData["ErrorMessage"] = "La orden especificada no fue encontrada.";
                return RedirectToAction(nameof(Index));
            }

            var total = manoObra + repuestos;
            orden.Presupuesto = total;
            if (!string.IsNullOrWhiteSpace(detalle))
            {
                orden.ObservacionesTaller = string.IsNullOrWhiteSpace(orden.ObservacionesTaller)
                    ? $"[Presupuesto: Mano de obra ${manoObra:F2}, Repuestos ${repuestos:F2}]. Detalle: {detalle}"
                    : $"{orden.ObservacionesTaller} | [Presupuesto: ${total:F2}]: {detalle}";
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Presupuesto de ${total:F2} emitido para la orden #{orden.CodigoOrden}.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarOrden(int id)
        {
            var orden = await _context.OrdenesMantenimiento.FindAsync(id);
            if (orden == null)
            {
                TempData["ErrorMessage"] = "La orden especificada no fue encontrada.";
                return RedirectToAction(nameof(Index));
            }

            var codigo = orden.CodigoOrden;
            _context.OrdenesMantenimiento.Remove(orden);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Orden #{codigo} eliminada correctamente de la base de datos.";
            return RedirectToAction(nameof(Index));
        }

        #endregion
    }
}
