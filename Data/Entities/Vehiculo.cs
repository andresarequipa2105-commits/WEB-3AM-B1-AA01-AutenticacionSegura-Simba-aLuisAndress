using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MantenimientosDeAutos.Data.Entities
{
    [Table("Vehiculos")]
    public class Vehiculo
    {
        [Key]
        public int Id { get; set; }

        public string? UserId { get; set; }

        [Required(ErrorMessage = "La placa es obligatoria.")]
        [StringLength(10)]
        public string Placa { get; set; } = string.Empty;

        [Required(ErrorMessage = "La marca es obligatoria.")]
        [StringLength(50)]
        public string Marca { get; set; } = string.Empty;

        [Required(ErrorMessage = "El modelo es obligatorio.")]
        [StringLength(50)]
        public string Modelo { get; set; } = string.Empty;

        [Range(1980, 2030)]
        public int Anio { get; set; }

        [StringLength(30)]
        public string Tipo { get; set; } = "Sedán";

        [StringLength(30)]
        public string? Color { get; set; }

        public int Kilometraje { get; set; }

        public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;

        [ForeignKey("UserId")]
        public virtual ApplicationUser? User { get; set; }
    }
}
