using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MantenimientosDeAutos.Data.Entities;
using MantenimientosDeAutos.Models.ViewModels;
using MantenimientosDeAutos.Services.Interfaces;

namespace MantenimientosDeAutos.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ILogger<UserService> _logger;

        public UserService(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            ILogger<UserService> logger)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _logger = logger;
        }

        public async Task<List<UserListViewModel>> GetAllUsersAsync()
        {
            var users = await _userManager.Users.OrderByDescending(u => u.FechaRegistro).ToListAsync();
            var result = new List<UserListViewModel>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                var isLockedOut = await _userManager.IsLockedOutAsync(user);

                result.Add(new UserListViewModel
                {
                    Id = user.Id,
                    NombreCompleto = user.NombreCompleto,
                    Cedula = user.Cedula,
                    Email = user.Email ?? string.Empty,
                    Telefono = user.Telefono,
                    Rol = roles.FirstOrDefault() ?? "Sin Rol",
                    EstaActivo = user.EstaActivo,
                    IsLockedOut = isLockedOut,
                    FechaRegistro = user.FechaRegistro
                });
            }

            return result;
        }

        public async Task<ApplicationUser?> GetUserByIdAsync(string id)
        {
            return await _userManager.FindByIdAsync(id);
        }

        public async Task<ProfileViewModel?> GetProfileAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return null;

            var roles = await _userManager.GetRolesAsync(user);

            return new ProfileViewModel
            {
                Id = user.Id,
                NombreCompleto = user.NombreCompleto,
                Cedula = user.Cedula,
                Email = user.Email ?? string.Empty,
                Telefono = user.Telefono,
                Rol = roles.FirstOrDefault() ?? "Cliente",
                EstaActivo = user.EstaActivo,
                FechaRegistro = user.FechaRegistro
            };
        }

        public async Task<(bool Success, string? ErrorMessage)> UpdateProfileAsync(string userId, ProfileViewModel model)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return (false, "Usuario no encontrado.");
            }

            user.NombreCompleto = model.NombreCompleto.Trim();
            user.Telefono = model.Telefono?.Trim();

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                var errors = string.Join(" ", result.Errors.Select(e => e.Description));
                return (false, errors);
            }

            return (true, null);
        }

        public async Task<(bool Success, string? ErrorMessage)> ChangePasswordAsync(string userId, ChangePasswordViewModel model)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return (false, "Usuario no encontrado.");
            }

            var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
            if (!result.Succeeded)
            {
                var errors = string.Join(" ", result.Errors.Select(e => e.Description));
                return (false, errors);
            }

            return (true, null);
        }

        public async Task<(bool Success, string? ErrorMessage)> ToggleUserStatusAsync(string currentUserId, string targetUserId)
        {
            var targetUser = await _userManager.FindByIdAsync(targetUserId);
            if (targetUser == null)
            {
                return (false, "Usuario destinatario no encontrado.");
            }

            var isTargetAdmin = await _userManager.IsInRoleAsync(targetUser, "Administrador");

            // Si se intenta DESHABILITAR a un administrador:
            if (targetUser.EstaActivo && isTargetAdmin)
            {
                // Regla de seguridad: Contar cuántos administradores activos existen
                var admins = await _userManager.GetUsersInRoleAsync("Administrador");
                var activeAdminsCount = admins.Count(a => a.EstaActivo);

                if (activeAdminsCount <= 1)
                {
                    return (false, "Operación denegada: No se puede desactivar al único Administrador activo del sistema.");
                }

                if (currentUserId == targetUserId)
                {
                    return (false, "Operación denegada: No puede desactivar su propia cuenta de Administrador.");
                }
            }

            // Invertir estado
            targetUser.EstaActivo = !targetUser.EstaActivo;
            var updateResult = await _userManager.UpdateAsync(targetUser);

            if (!updateResult.Succeeded)
            {
                return (false, "Error al actualizar el estado del usuario.");
            }

            _logger.LogInformation("Estado de usuario {Email} cambiado a {Status} por el usuario {AdminId}",
                targetUser.Email, targetUser.EstaActivo ? "Activo" : "Inactivo", currentUserId);

            return (true, null);
        }

        public async Task<(bool Success, string? ErrorMessage)> ChangeUserRoleAsync(string currentUserId, string targetUserId, string newRole)
        {
            if (newRole != "Administrador" && newRole != "Cliente")
            {
                return (false, "El rol especificado no es válido.");
            }

            var targetUser = await _userManager.FindByIdAsync(targetUserId);
            if (targetUser == null)
            {
                return (false, "Usuario destinatario no encontrado.");
            }

            var currentRoles = await _userManager.GetRolesAsync(targetUser);
            var isCurrentlyAdmin = currentRoles.Contains("Administrador");

            // Regla de seguridad: Si se degrada de Administrador a Cliente
            if (isCurrentlyAdmin && newRole != "Administrador")
            {
                var admins = await _userManager.GetUsersInRoleAsync("Administrador");
                var activeAdminsCount = admins.Count(a => a.EstaActivo);

                if (activeAdminsCount <= 1)
                {
                    return (false, "Operación denegada: No se puede cambiar el rol del único Administrador activo del sistema.");
                }

                if (currentUserId == targetUserId)
                {
                    return (false, "Operación denegada: No puede remover su propio rol de Administrador.");
                }
            }

            // Remover roles actuales y asignar el nuevo
            var removeResult = await _userManager.RemoveFromRolesAsync(targetUser, currentRoles);
            if (!removeResult.Succeeded)
            {
                return (false, "Error al remover roles anteriores.");
            }

            var addResult = await _userManager.AddToRoleAsync(targetUser, newRole);
            if (!addResult.Succeeded)
            {
                return (false, "Error al asignar el nuevo rol.");
            }

            _logger.LogInformation("Rol de {Email} actualizado a {Role} por el administrador {AdminId}",
                targetUser.Email, newRole, currentUserId);

            return (true, null);
        }
    }
}
