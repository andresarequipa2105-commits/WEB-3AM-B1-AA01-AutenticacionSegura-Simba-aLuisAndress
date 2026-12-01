namespace MantenimientosDeAutos.Services
{
    public class EmailSettings
    {
        public string SmtpHost { get; set; } = "smtp.gmail.com";
        public int SmtpPort { get; set; } = 587;
        public string SenderName { get; set; } = "AUTONEX - Centro Automotriz";
        public string SenderEmail { get; set; } = "notificaciones@autonex.com";
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
        public bool EnableSsl { get; set; } = true;

        // Soporte alternativo para proveedor de correo vía API (Resend, Brevo, SendGrid)
        public string? ApiKey { get; set; }
        public string? ApiUrl { get; set; }
    }
}
