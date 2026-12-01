using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MantenimientosDeAutos.Data.Entities;

namespace MantenimientosDeAutos.Data
{
    /// <summary>
    /// Contexto de base de datos de Entity Framework Core para la autenticación y seguridad con ASP.NET Core Identity.
    /// Hereda de IdentityDbContext configurado con la entidad personalizada ApplicationUser.
    /// </summary>
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Vehiculo> Vehiculos { get; set; } = null!;
        public DbSet<OrdenMantenimiento> OrdenesMantenimiento { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configuración adicional del modelo de usuario
            builder.Entity<ApplicationUser>(entity =>
            {
                // Índice único para la cédula de identidad ecuatoriana (10 dígitos)
                entity.HasIndex(u => u.Cedula)
                      .IsUnique()
                      .HasDatabaseName("IX_ApplicationUsers_Cedula");

                entity.Property(u => u.Cedula)
                      .HasMaxLength(10)
                      .IsRequired();

                entity.Property(u => u.NombreCompleto)
                      .HasMaxLength(100)
                      .IsRequired();

                entity.Property(u => u.Telefono)
                      .HasMaxLength(15);
            });
        }
    }
}
