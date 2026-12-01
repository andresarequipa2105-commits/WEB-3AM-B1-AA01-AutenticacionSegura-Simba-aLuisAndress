using MantenimientosDeAutos.Data.Entities;
using MantenimientosDeAutos.Models.ViewModels;

namespace MantenimientosDeAutos.Services.Interfaces
{
    public interface IUserService
    {
        Task<List<UserListViewModel>> GetAllUsersAsync();
        Task<ApplicationUser?> GetUserByIdAsync(string id);
        Task<ProfileViewModel?> GetProfileAsync(string userId);
        Task<(bool Success, string? ErrorMessage)> UpdateProfileAsync(string userId, ProfileViewModel model);
        Task<(bool Success, string? ErrorMessage)> ChangePasswordAsync(string userId, ChangePasswordViewModel model);
        Task<(bool Success, string? ErrorMessage)> ToggleUserStatusAsync(string currentUserId, string targetUserId);
        Task<(bool Success, string? ErrorMessage)> ChangeUserRoleAsync(string currentUserId, string targetUserId, string newRole);
    }
}
