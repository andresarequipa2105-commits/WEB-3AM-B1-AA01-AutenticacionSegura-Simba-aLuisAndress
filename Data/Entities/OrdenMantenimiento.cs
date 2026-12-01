using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MantenimientosDeAutos.Data.Entities
{
    [Table("OrdenesMantenimiento")]
    public class OrdenMantenimiento
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(20)]
        public string CodigoOrden { get; set; } = string.Empty;

        public string? UserId { get; set; }

        public int? VehiculoId { get; set; }

        [StringLength(100)]
        public string VehiculoTexto { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string ClienteNombre { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        public string ClienteCedula { get; set; } = string.Empty;

        [StringLength(20)]
        public string ClienteTelefono { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string ClienteCorreo { get; set; } = string.Empty;

        [Required]
        public string ServiciosSolicitados { get; set; } = string.Empty;

        [Required]
        public string Descripcion { get; set; } = string.Empty;

        public DateTime FechaIngreso { get; set; } = DateTime.UtcNow;

        [StringLength(20)]
        public string Estado { get; set; } = "Pendiente"; // "Pendiente", "En Proceso", "Finalizado"

        [Column(TypeName = "decimal(18,2)")]
        public decimal Presupuesto { get; set; } = 0.00m;

        public string? ObservacionesTaller { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

        [ForeignKey("UserId")]
        public virtual ApplicationUser? User { get; set; }

        [ForeignKey("VehiculoId")]
        public virtual Vehiculo? Vehiculo { get; set; }
    }
}
