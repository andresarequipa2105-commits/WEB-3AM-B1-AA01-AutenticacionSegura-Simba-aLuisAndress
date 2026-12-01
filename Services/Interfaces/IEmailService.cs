namespace MantenimientosDeAutos.Services.Interfaces
{
    public interface IEmailService
    {
        Task SendEmailAsync(string toEmail, string subject, string htmlMessage);
        Task SendPasswordResetEmailAsync(string toEmail, string resetLink, string? verificationCode = null);
    }
}
