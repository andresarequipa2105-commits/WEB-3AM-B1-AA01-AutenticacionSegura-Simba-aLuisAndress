using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MantenimientosDeAutos.Data.Entities;
using MantenimientosDeAutos.Models.ViewModels;
using MantenimientosDeAutos.Services.Interfaces;

namespace MantenimientosDeAutos.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAuthService _authService;
        private readonly IUserService _userService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<AccountController> _logger;

        public AccountController(
            IAuthService _authService,
            IUserService userService,
            UserManager<ApplicationUser> userManager,
            ILogger<AccountController> logger)
        {
            this._authService = _authService;
            _userService = userService;
            _userManager = userManager;
            _logger = logger;
        }

        #region Registro

        [HttpGet]
        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }
            return View(new RegisterViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var (success, errorMessage) = await _authService.RegisterAsync(model);
            if (!success)
            {
                ModelState.AddModelError(string.Empty, errorMessage ?? "Error al procesar el registro.");
                return View(model);
            }

            TempData["SuccessMessage"] = "Registro exitoso. Ya puede iniciar sesión con sus credenciales.";
            return RedirectToAction(nameof(Login));
        }

        #endregion

        #region Inicio de Sesión y Cierre

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }

            ViewData["ReturnUrl"] = returnUrl;
            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _authService.LoginAsync(model);

            if (result.Succeeded)
            {
                _logger.LogInformation("Usuario autenticado: {Email}", model.Email);

                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }

                var user = await _userManager.FindByEmailAsync(model.Email);
                if (user != null && await _userManager.IsInRoleAsync(user, "Administrador"))
                {
                    return RedirectToAction("Index", "Admin");
                }

                return RedirectToAction("Index", "Client");
            }

            if (result.IsLockedOut)
            {
                _logger.LogWarning("Cuenta bloqueada por intentos fallidos: {Email}", model.Email);
                ModelState.AddModelError(string.Empty, "Su cuenta ha sido bloqueada temporalmente debido a múltiples intentos fallidos. Intente nuevamente en 10 minutos.");
                return View(model);
            }

            if (result.IsNotAllowed)
            {
                ModelState.AddModelError(string.Empty, "Su cuenta se encuentra inactiva. Por favor comuníquese con el administrador del sistema.");
                return View(model);
            }

            // Mensaje genérico de error de seguridad
            ModelState.AddModelError(string.Empty, "Credenciales inválidas. Por favor verifique su correo y contraseña.");
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _authService.LogoutAsync();
            TempData["SuccessMessage"] = "Ha cerrado sesión de forma segura.";
            return RedirectToAction("Index", "Home");
        }

        #endregion

        #region Recuperación de Contraseña

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View(new ForgotPasswordViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string generatedUrl = string.Empty;
            await _authService.ProcessForgotPasswordAsync(model.Email, (userId, token) =>
            {
                generatedUrl = Url.Action("ResetPassword", "Account", new { token, email = model.Email }, Request.Scheme) 
                       ?? string.Empty;
                return generatedUrl;
            });

            TempData["UserEmail"] = model.Email;
            TempData["DevResetUrl"] = generatedUrl;

            return RedirectToAction(nameof(ForgotPasswordConfirmation));
        }

        [HttpGet]
        public IActionResult ForgotPasswordConfirmation()
        {
            return View();
        }

        [HttpGet]
        public IActionResult ResetPassword(string? token = null, string? email = null)
        {
            var model = new ResetPasswordViewModel
            {
                Token = token ?? string.Empty,
                Email = email ?? string.Empty
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var (success, errorMessage) = await _authService.ResetPasswordAsync(model);
            if (!success)
            {
                ModelState.AddModelError(string.Empty, errorMessage ?? "Error al restablecer la contraseña. El enlace puede haber caducado.");
                return View(model);
            }

            return RedirectToAction(nameof(ResetPasswordConfirmation));
        }

        [HttpGet]
        public IActionResult ResetPasswordConfirmation()
        {
            return View();
        }

        #endregion

        #region Perfil y Cambio de Contraseña

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            var profile = await _userService.GetProfileAsync(userId);
            if (profile == null)
            {
                return NotFound("Perfil no encontrado.");
            }

            return View(profile);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(ProfileViewModel model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var (success, errorMessage) = await _userService.UpdateProfileAsync(userId, model);
            if (!success)
            {
                ModelState.AddModelError(string.Empty, errorMessage ?? "Error al actualizar los datos.");
                return View(model);
            }

            TempData["SuccessMessage"] = "Datos de perfil actualizados correctamente.";
            return RedirectToAction(nameof(Profile));
        }

        [Authorize]
        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View(new ChangePasswordViewModel());
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var (success, errorMessage) = await _userService.ChangePasswordAsync(userId, model);
            if (!success)
            {
                ModelState.AddModelError(string.Empty, errorMessage ?? "Error al cambiar la contraseña. Verifique que su contraseña actual sea correcta.");
                return View(model);
            }

            TempData["SuccessMessage"] = "Su contraseña ha sido modificada con éxito.";
            return RedirectToAction(nameof(Profile));
        }

        #endregion

        #region Acceso Denegado

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        #endregion
    }
}
