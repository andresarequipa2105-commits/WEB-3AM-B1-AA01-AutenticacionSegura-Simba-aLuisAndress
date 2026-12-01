using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MantenimientosDeAutos.Data;
using MantenimientosDeAutos.Data.Entities;
using MantenimientosDeAutos.Models.ViewModels;

namespace MantenimientosDeAutos.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<HomeController> _logger;

        public HomeController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            ILogger<HomeController> logger)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Solicitar(string? servicio = null)
        {
            var model = new SolicitudViewModel();
            if (!string.IsNullOrEmpty(servicio))
            {
                model.Servicios.Add(servicio);
            }

            if (User.Identity?.IsAuthenticated == true)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (!string.IsNullOrEmpty(userId))
                {
                    var user = await _userManager.FindByIdAsync(userId);
                    if (user != null)
                    {
                        model.ClienteNombre = user.NombreCompleto;
                        model.ClienteCedula = user.Cedula;
                        model.ClienteTelefono = user.Telefono;
                        model.ClienteCorreo = user.Email;

                        model.VehiculosRegistrados = await _context.Vehiculos
                            .Where(v => v.UserId == userId)
                            .OrderByDescending(v => v.FechaRegistro)
                            .ToListAsync();
                    }
                }
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Solicitar(SolicitudViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.ClienteNombre) || 
                string.IsNullOrWhiteSpace(model.ClienteCedula) || 
                string.IsNullOrWhiteSpace(model.ClienteCorreo))
            {
                TempData["ErrorMessage"] = "Por favor complete los campos obligatorios del propietario (Nombre, Cédula, Correo).";
                return RedirectToAction(nameof(Solicitar));
            }

            string? userId = null;
            if (User.Identity?.IsAuthenticated == true)
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            }

            int? finalVehiculoId = model.VehiculoId;
            string vehiculoTexto = "";

            if (model.VehiculoId.HasValue && model.VehiculoId.Value > 0)
            {
                var veh = await _context.Vehiculos.FindAsync(model.VehiculoId.Value);
                if (veh != null)
                {
                    vehiculoTexto = $"{veh.Marca} {veh.Modelo} {veh.Anio} [{veh.Placa}]";
                }
            }
            else if (!string.IsNullOrWhiteSpace(model.VehMarca) && !string.IsNullOrWhiteSpace(model.VehPlaca))
            {
                var marcaClean = model.VehMarca.Trim();
                var modeloClean = string.IsNullOrWhiteSpace(model.VehModelo) ? "General" : model.VehModelo.Trim();
                var placaClean = model.VehPlaca.Trim().ToUpper();
                var anioClean = model.VehAnio ?? DateTime.UtcNow.Year;

                vehiculoTexto = $"{marcaClean} {modeloClean} {anioClean} [{placaClean}]";

                // Si el cliente tiene sesión iniciada, registrar también el vehículo en su cuenta
                if (!string.IsNullOrEmpty(userId))
                {
                    var nuevoVeh = new Vehiculo
                    {
                        UserId = userId,
                        Marca = marcaClean,
                        Modelo = modeloClean,
                        Anio = anioClean,
                        Placa = placaClean,
                        Tipo = model.VehTipo ?? "Sedán",
                        FechaRegistro = DateTime.UtcNow
                    };
                    _context.Vehiculos.Add(nuevoVeh);
                    await _context.SaveChangesAsync();
                    finalVehiculoId = nuevoVeh.Id;
                }
            }
            else
            {
                vehiculoTexto = "Vehículo a definir en taller";
            }

            var cedulaClean = model.ClienteCedula.Trim();
            if (cedulaClean.Length > 10) cedulaClean = cedulaClean.Substring(0, 10);

            var telClean = (model.ClienteTelefono ?? "").Trim();
            if (telClean.Length > 20) telClean = telClean.Substring(0, 20);

            var nombreClean = model.ClienteNombre.Trim();
            if (nombreClean.Length > 100) nombreClean = nombreClean.Substring(0, 100);

            var correoClean = model.ClienteCorreo.Trim();
            if (correoClean.Length > 100) correoClean = correoClean.Substring(0, 100);

            if (vehiculoTexto.Length > 100) vehiculoTexto = vehiculoTexto.Substring(0, 100);

            var serviciosStr = model.Servicios != null && model.Servicios.Any() 
                ? string.Join(", ", model.Servicios) 
                : "Mantenimiento General";

            var count = await _context.OrdenesMantenimiento.CountAsync();
            var codigoOrden = $"ATX-{1001 + count}";

            var nuevaOrden = new OrdenMantenimiento
            {
                CodigoOrden = codigoOrden,
                UserId = userId,
                VehiculoId = finalVehiculoId,
                VehiculoTexto = vehiculoTexto,
                ClienteNombre = nombreClean,
                ClienteCedula = cedulaClean,
                ClienteTelefono = telClean,
                ClienteCorreo = correoClean,
                ServiciosSolicitados = serviciosStr,
                Descripcion = string.IsNullOrWhiteSpace(model.Descripcion) ? "Revisión técnica de taller." : model.Descripcion.Trim(),
                FechaIngreso = model.FechaDeseada ?? DateTime.UtcNow,
                Estado = "Pendiente",
                Presupuesto = 0.00m,
                ObservacionesTaller = "Solicitud ingresada desde la plataforma web. Pendiente diagnóstico inicial.",
                FechaCreacion = DateTime.UtcNow
            };

            _context.OrdenesMantenimiento.Add(nuevaOrden);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Solicitud #{codigoOrden} agendada exitosamente en AUTONEX.";

            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Client");
            }

            return RedirectToAction("Index", "Home");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
    }
}
