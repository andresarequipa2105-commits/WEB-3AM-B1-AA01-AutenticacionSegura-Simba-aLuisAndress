using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace MantenimientosDeAutos.Data.Entities
{
    /// <summary>
    /// Entidad de usuario personalizada que extiende IdentityUser de ASP.NET Core Identity.
    /// Incorpora campos de negocio requeridos: Cédula, Nombre Completo, Teléfono y Estado de Activación.
    /// </summary>
    public class ApplicationUser : IdentityUser
    {
        [Required(ErrorMessage = "El nombre completo es obligatorio.")]
        [StringLength(100, ErrorMessage = "El nombre completo no puede superar los 100 caracteres.")]
        [Display(Name = "Nombre Completo")]
        public string NombreCompleto { get; set; } = string.Empty;

        [Required(ErrorMessage = "El número de cédula es obligatorio.")]
        [StringLength(10, MinimumLength = 10, ErrorMessage = "La cédula debe contener exactamente 10 dígitos.")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "La cédula debe estar compuesta únicamente por 10 dígitos numéricos.")]
        [Display(Name = "Cédula de Identidad")]
        public string Cedula { get; set; } = string.Empty;

        [StringLength(15, ErrorMessage = "El teléfono no puede superar los 15 caracteres.")]
        [Display(Name = "Teléfono de Contacto")]
        public string? Telefono { get; set; }

        [Display(Name = "Fecha de Registro")]
        public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;

        [Display(Name = "Cuenta Activa")]
        public bool EstaActivo { get; set; } = true;
    }
}
