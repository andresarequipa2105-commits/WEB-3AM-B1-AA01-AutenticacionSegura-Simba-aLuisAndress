using Microsoft.AspNetCore.Identity;
using MantenimientosDeAutos.Data.Entities;

namespace MantenimientosDeAutos.Data
{
    /// <summary>
    /// Sembrador inicial de datos para inicializar roles del sistema y usuarios de prueba requeridos en el módulo AA01.
    /// Garantiza la existencia de roles 'Administrador' y 'Cliente', así como cuentas operativas con contraseñas seguras.
    /// </summary>
    public static class DbInitializer
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var logger = serviceProvider.GetRequiredService<ILogger<ApplicationDbContext>>();

            // 1. Creación de Roles si no existen
            string[] roles = { "Administrador", "Cliente" };
            foreach (var roleName in roles)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    var roleResult = await roleManager.CreateAsync(new IdentityRole(roleName));
                    if (roleResult.Succeeded)
                    {
                        logger.LogInformation("Rol creado exitosamente: {Role}", roleName);
                    }
                }
            }

            // 2. Sembrado de Administrador Principal
            var adminEmail = "admin@autonex.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    NombreCompleto = "Administrador del Sistema",
                    Cedula = "1712345678",
                    Telefono = "0991234567",
                    EmailConfirmed = true,
                    EstaActivo = true,
                    FechaRegistro = DateTime.UtcNow
                };

                var createResult = await userManager.CreateAsync(adminUser, "admin123");
                if (createResult.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Administrador");
                    logger.LogInformation("Usuario Administrador sembrado exitosamente: {Email}", adminEmail);
                }
            }
            else
            {
                // Asegurar que la contraseña demo sea admin123 y la cuenta esté activa y desbloqueada
                var token = await userManager.GeneratePasswordResetTokenAsync(adminUser);
                await userManager.ResetPasswordAsync(adminUser, token, "admin123");
                adminUser.AccessFailedCount = 0;
                adminUser.LockoutEnd = null;
                adminUser.EstaActivo = true;
                await userManager.UpdateAsync(adminUser);
            }

            // 3. Sembrado de Cliente de Prueba 1
            var client1Email = "carlos.mendoza@email.com";
            var client1User = await userManager.FindByEmailAsync(client1Email);
            if (client1User == null)
            {
                client1User = new ApplicationUser
                {
                    UserName = client1Email,
                    Email = client1Email,
                    NombreCompleto = "Carlos Mendoza",
                    Cedula = "1723456789",
                    Telefono = "0987654321",
                    EmailConfirmed = true,
                    EstaActivo = true,
                    FechaRegistro = DateTime.UtcNow
                };

                var createResult = await userManager.CreateAsync(client1User, "cliente123");
                if (createResult.Succeeded)
                {
                    await userManager.AddToRoleAsync(client1User, "Cliente");
                    logger.LogInformation("Cliente 1 sembrado exitosamente: {Email}", client1Email);
                }
            }
            else
            {
                var token = await userManager.GeneratePasswordResetTokenAsync(client1User);
                await userManager.ResetPasswordAsync(client1User, token, "cliente123");
                client1User.AccessFailedCount = 0;
                client1User.LockoutEnd = null;
                client1User.EstaActivo = true;
                await userManager.UpdateAsync(client1User);
            }

            // 4. Sembrado de Cliente de Prueba 2
            var client2Email = "maria.perez@email.com";
            var client2User = await userManager.FindByEmailAsync(client2Email);
            if (client2User == null)
            {
                client2User = new ApplicationUser
                {
                    UserName = client2Email,
                    Email = client2Email,
                    NombreCompleto = "María Pérez",
                    Cedula = "1734567890",
                    Telefono = "0976543210",
                    EmailConfirmed = true,
                    EstaActivo = true,
                    FechaRegistro = DateTime.UtcNow
                };

                var createResult = await userManager.CreateAsync(client2User, "cliente123");
                if (createResult.Succeeded)
                {
                    await userManager.AddToRoleAsync(client2User, "Cliente");
                    logger.LogInformation("Cliente 2 sembrado exitosamente: {Email}", client2Email);
                }
            }
            else
            {
                var token = await userManager.GeneratePasswordResetTokenAsync(client2User);
                await userManager.ResetPasswordAsync(client2User, token, "cliente123");
                client2User.AccessFailedCount = 0;
                client2User.LockoutEnd = null;
                client2User.EstaActivo = true;
                await userManager.UpdateAsync(client2User);
            }

            // 5. Sembrado de Vehículos y Órdenes Iniciales (CRUD completo en base de datos)
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
            if (!context.Vehiculos.Any())
            {
                var veh1 = new Vehiculo
                {
                    UserId = client1User?.Id,
                    Marca = "Toyota",
                    Modelo = "Corolla",
                    Anio = 2021,
                    Placa = "PCX-4589",
                    Tipo = "Sedán",
                    Color = "Blanco",
                    Kilometraje = 45000,
                    FechaRegistro = DateTime.UtcNow.AddMonths(-3)
                };
                var veh2 = new Vehiculo
                {
                    UserId = client1User?.Id,
                    Marca = "Chevrolet",
                    Modelo = "D-Max 4x4",
                    Anio = 2023,
                    Placa = "TDA-8821",
                    Tipo = "Camioneta",
                    Color = "Gris",
                    Kilometraje = 28000,
                    FechaRegistro = DateTime.UtcNow.AddMonths(-2)
                };
                var veh3 = new Vehiculo
                {
                    UserId = client2User?.Id,
                    Marca = "Hyundai",
                    Modelo = "Tucson",
                    Anio = 2022,
                    Placa = "GBN-3342",
                    Tipo = "SUV",
                    Color = "Azul",
                    Kilometraje = 35000,
                    FechaRegistro = DateTime.UtcNow.AddMonths(-1)
                };

                context.Vehiculos.AddRange(veh1, veh2, veh3);
                await context.SaveChangesAsync();

                if (!context.OrdenesMantenimiento.Any())
                {
                    context.OrdenesMantenimiento.AddRange(
                        new OrdenMantenimiento
                        {
                            CodigoOrden = "ATX-1001",
                            UserId = client1User?.Id,
                            VehiculoId = veh1.Id,
                            VehiculoTexto = "Toyota Corolla 2021 [PCX-4589]",
                            ClienteNombre = "Carlos Mendoza",
                            ClienteCedula = "1723456789",
                            ClienteTelefono = "0987654321",
                            ClienteCorreo = client1Email,
                            ServiciosSolicitados = "Mantenimiento Preventivo, Sistema Eléctrico y Batería",
                            Descripcion = "Cambio de aceite sintético 5W-30 y revisión del alternador.",
                            FechaIngreso = DateTime.UtcNow.AddDays(-10),
                            Estado = "Finalizado",
                            Presupuesto = 65.00m,
                            ObservacionesTaller = "Servicio completado conforme a especificaciones."
                        },
                        new OrdenMantenimiento
                        {
                            CodigoOrden = "ATX-1002",
                            UserId = client1User?.Id,
                            VehiculoId = veh2.Id,
                            VehiculoTexto = "Chevrolet D-Max 4x4 2023 [TDA-8821]",
                            ClienteNombre = "Carlos Mendoza",
                            ClienteCedula = "1723456789",
                            ClienteTelefono = "0987654321",
                            ClienteCorreo = client1Email,
                            ServiciosSolicitados = "Servicio de Frenos, Neumáticos y Alineación",
                            Descripcion = "Cambio de pastillas delanteras y alineación 3D computarizada.",
                            FechaIngreso = DateTime.UtcNow.AddDays(-2),
                            Estado = "En Proceso",
                            Presupuesto = 145.00m,
                            ObservacionesTaller = "Vehículo en rampa de alineación."
                        },
                        new OrdenMantenimiento
                        {
                            CodigoOrden = "ATX-1003",
                            UserId = client2User?.Id,
                            VehiculoId = veh3.Id,
                            VehiculoTexto = "Hyundai Tucson 2022 [GBN-3342]",
                            ClienteNombre = "María Pérez",
                            ClienteCedula = "1734567890",
                            ClienteTelefono = "0976543210",
                            ClienteCorreo = client2Email,
                            ServiciosSolicitados = "Diagnóstico Computarizado, Suspensión y Dirección",
                            Descripcion = "Testigo Check Engine encendido y ruido en amortiguador delantero.",
                            FechaIngreso = DateTime.UtcNow.AddHours(-5),
                            Estado = "Pendiente",
                            Presupuesto = 35.00m,
                            ObservacionesTaller = "Recepción de vehículo en espera de escaneo."
                        }
                    );
                    await context.SaveChangesAsync();
                }
            }
        }
    }
}
