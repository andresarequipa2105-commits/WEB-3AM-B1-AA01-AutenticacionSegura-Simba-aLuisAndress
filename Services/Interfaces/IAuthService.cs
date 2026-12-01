using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using MantenimientosDeAutos.Data.Entities;
using MantenimientosDeAutos.Models.ViewModels;

namespace MantenimientosDeAutos.Services.Interfaces
{
    public interface IAuthService
    {
        Task<(bool Success, string? ErrorMessage)> RegisterAsync(RegisterViewModel model);
        Task<SignInResult> LoginAsync(LoginViewModel model);
        Task LogoutAsync();
        Task<(bool Success, string? ErrorMessage)> ProcessForgotPasswordAsync(string email, Func<string, string, string> resetUrlGenerator);
        Task<(bool Success, string? ErrorMessage)> ResetPasswordAsync(ResetPasswordViewModel model);
        Task<ApplicationUser?> GetCurrentUserAsync(ClaimsPrincipal userPrincipal);
    }
}
