using MantenimientosDeAutos.Data.Entities;

namespace MantenimientosDeAutos.Models.ViewModels
{
    public class AdminDashboardViewModel
    {
        public List<UserListViewModel> Usuarios { get; set; } = new();
        public List<OrdenMantenimiento> Ordenes { get; set; } = new();

        public int TotalUsuarios { get; set; }
        public int UsuariosActivos { get; set; }
        public int UsuariosInactivos { get; set; }
        public int TotalAdmins { get; set; }
        public int TotalClientes { get; set; }
        public int TotalVehiculos { get; set; }
        public int TotalOrdenes { get; set; }
        public int OrdenesPendientes { get; set; }
        public int OrdenesProceso { get; set; }
        public int OrdenesFinalizadas { get; set; }
    }
}
