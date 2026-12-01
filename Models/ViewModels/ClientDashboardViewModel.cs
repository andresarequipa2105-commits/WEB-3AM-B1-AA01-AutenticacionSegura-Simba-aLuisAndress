using MantenimientosDeAutos.Data.Entities;

namespace MantenimientosDeAutos.Models.ViewModels
{
    public class ClientDashboardViewModel
    {
        public ProfileViewModel Profile { get; set; } = new();
        public List<Vehiculo> Vehiculos { get; set; } = new();
        public List<OrdenMantenimiento> Ordenes { get; set; } = new();
    }
}
