using MantenimientosDeAutos.Data.Entities;

namespace MantenimientosDeAutos.Models.ViewModels
{
    public class SolicitudViewModel
    {
        public string? ClienteNombre { get; set; }
        public string? ClienteCedula { get; set; }
        public string? ClienteTelefono { get; set; }
        public string? ClienteCorreo { get; set; }

        public int? VehiculoId { get; set; }
        public string? VehMarca { get; set; }
        public string? VehModelo { get; set; }
        public int? VehAnio { get; set; }
        public string? VehPlaca { get; set; }
        public string? VehTipo { get; set; }

        public List<string> Servicios { get; set; } = new();
        public string? Descripcion { get; set; }
        public DateTime? FechaDeseada { get; set; }

        public List<Vehiculo> VehiculosRegistrados { get; set; } = new();
    }
}
