using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MantenimientosDeAutos.Data;
using MantenimientosDeAutos.Data.Entities;
using MantenimientosDeAutos.Services;
using MantenimientosDeAutos.Services.Implementations;
using MantenimientosDeAutos.Services.Interfaces;

// Detección automática del directorio raíz del proyecto (tanto en depuración directa como en CLI)
var contentRoot = Directory.GetCurrentDirectory();
if (!Directory.Exists(Path.Combine(contentRoot, "wwwroot")) && Directory.Exists(Path.Combine(contentRoot, "..", "..", "..", "wwwroot")))
{
    contentRoot = Path.GetFullPath(Path.Combine(contentRoot, "..", "..", ".."));
}

var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args,
    ContentRootPath = contentRoot
});

// 1. Configuración de Base de Datos SQL Server con EF Core
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? throw new InvalidOperationException("Cadena de conexión 'DefaultConnection' no encontrada.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// 2. Configuración de ASP.NET Core Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    // Políticas de seguridad de contraseñas flexibles (permite admin123, cliente123 y cualquier clave de 6+ caracteres)
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequiredLength = 6;
    options.Password.RequiredUniqueChars = 1;

    // Políticas de bloqueo por intentos fallidos (Lockout)
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 10; // 10 intentos para evitar bloqueos accidentales
    options.Lockout.AllowedForNewUsers = true;

    // Configuración de usuario
    options.User.RequireUniqueEmail = true;
    options.SignIn.RequireConfirmedAccount = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// 3. Configuración de Cookies de Autenticación
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.ExpireTimeSpan = TimeSpan.FromDays(14); // Soporte de cookie persistente "Recordarme"
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.SlidingExpiration = true;
});

// 4. Configuración de Servicios de Capa de Negocio (3 Capas)
builder.Services.AddHttpClient();

// Configuración robusta de EmailSettings: User Secrets + Variables de Entorno
builder.Services.Configure<EmailSettings>(options =>
{
    // 1. Cargar desde appsettings.json y User Secrets (SmtpSettings)
    builder.Configuration.GetSection("SmtpSettings").Bind(options);

    // 2. Soporte para Variables de Entorno del Sistema o Servidor (opcional para el profesor/evaluador)
    var envUser = Environment.GetEnvironmentVariable("SMTP_USERNAME") 
                  ?? Environment.GetEnvironmentVariable("SmtpSettings__Username")
                  ?? Environment.GetEnvironmentVariable("SmtpSettings:Username");
    if (!string.IsNullOrWhiteSpace(envUser))
    {
        options.Username = envUser;
    }

    var envPass = Environment.GetEnvironmentVariable("SMTP_PASSWORD") 
                  ?? Environment.GetEnvironmentVariable("SmtpSettings__Password")
                  ?? Environment.GetEnvironmentVariable("SmtpSettings:Password");
    if (!string.IsNullOrWhiteSpace(envPass))
    {
        options.Password = envPass;
    }

    var envHost = Environment.GetEnvironmentVariable("SMTP_HOST") 
                  ?? Environment.GetEnvironmentVariable("SmtpSettings__SmtpHost");
    if (!string.IsNullOrWhiteSpace(envHost))
    {
        options.SmtpHost = envHost;
    }
});

builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<UserService>();

// 5. Soporte para Controladores y Vistas Razor
builder.Services.AddControllersWithViews();

var app = builder.Build();

// 6. Configuración de Pipeline HTTP
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// 7. Migración / Creación y Sembrado Automático de Datos Iniciales
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        context.Database.EnsureCreated();
        await DbInitializer.SeedAsync(services);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Error durante la inicialización o sembrado de la base de datos.");
    }
}

app.Run();
