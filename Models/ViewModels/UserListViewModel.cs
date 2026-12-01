namespace MantenimientosDeAutos.Models.ViewModels
{
    public class UserListViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string NombreCompleto { get; set; } = string.Empty;
        public string Cedula { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Telefono { get; set; }
        public string Rol { get; set; } = string.Empty;
        public bool EstaActivo { get; set; }
        public bool IsLockedOut { get; set; }
        public DateTime FechaRegistro { get; set; }
    }
}
