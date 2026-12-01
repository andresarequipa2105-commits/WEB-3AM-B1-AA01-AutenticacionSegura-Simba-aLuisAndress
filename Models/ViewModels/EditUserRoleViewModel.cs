using System.ComponentModel.DataAnnotations;

namespace MantenimientosDeAutos.Models.ViewModels
{
    public class EditUserRoleViewModel
    {
        [Required]
        public string UserId { get; set; } = string.Empty;

        [Display(Name = "Nombre Completo")]
        public string NombreCompleto { get; set; } = string.Empty;

        [Display(Name = "Correo Electrónico")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Rol Actual")]
        public string CurrentRole { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe seleccionar un rol.")]
        [Display(Name = "Nuevo Rol")]
        public string SelectedRole { get; set; } = string.Empty;

        public List<string> AvailableRoles { get; set; } = new();
    }
}
