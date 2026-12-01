using System.Text;
using System.Text.Json;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using MantenimientosDeAutos.Services.Interfaces;

namespace MantenimientosDeAutos.Services.Implementations
{
    /// <summary>
    /// Servicio de envío de correos electrónicos para el módulo AA01.
    /// Soporta envío real mediante:
    /// 1. Protocolo SMTP (Gmail, Outlook, Brevo, etc.) vía MailKit.
    /// 2. API REST de proveedor de correo (Resend, Brevo, SendGrid) mediante HttpClient.
    /// </summary>
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _emailSettings;
        private readonly ILogger<EmailService> _logger;
        private readonly IHttpClientFactory _httpClientFactory;

        public EmailService(
            IOptions<EmailSettings> emailSettings, 
            ILogger<EmailService> logger,
            IHttpClientFactory httpClientFactory)
        {
            _emailSettings = emailSettings.Value;
            _logger = logger;
            _httpClientFactory = httpClientFactory;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string htmlMessage)
        {
            try
            {
                // 1. Envío mediante API REST si se configuró un ApiKey (ej. Resend / Brevo)
                if (!string.IsNullOrWhiteSpace(_emailSettings.ApiKey))
                {
                    await SendViaApiAsync(toEmail, subject, htmlMessage);
                    return;
                }

                // 2. Envío mediante SMTP real si hay credenciales configuradas
                if (!string.IsNullOrWhiteSpace(_emailSettings.Username) && !string.IsNullOrWhiteSpace(_emailSettings.Password))
                {
                    await SendViaSmtpAsync(toEmail, subject, htmlMessage);
                    return;
                }

                // 3. Fallback informativo si aún no se han configurado credenciales en UserSecrets
                _logger.LogWarning("===============================================================================");
                _logger.LogWarning(">>> [SERVICIO DE CORREO AA01 - SIMULACIÓN EN CONSOLA (PENDIENTE CREDENCIALES)] <<<");
                _logger.LogWarning("Para activar el envío a buzón real, configure sus credenciales SMTP en User Secrets:");
                _logger.LogWarning("dotnet user-secrets set \"SmtpSettings:Username\" \"tu_correo@gmail.com\"");
                _logger.LogWarning("dotnet user-secrets set \"SmtpSettings:Password\" \"tu_clave_de_aplicacion_16_letras\"");
                _logger.LogInformation("Destinatario: {ToEmail}", toEmail);
                _logger.LogInformation("Asunto: {Subject}", subject);
                _logger.LogInformation("Contenido HTML: {Content}", htmlMessage);
                _logger.LogWarning("===============================================================================");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al enviar correo electrónico real a {ToEmail}", toEmail);
            }
        }

        private async Task SendViaSmtpAsync(string toEmail, string subject, string htmlMessage)
        {
            var email = new MimeMessage();
            
            // Si es Gmail, el remitente debe ser exactamente la cuenta autenticada para evitar bloqueos SPF/DMARC
            var senderAddress = _emailSettings.Username.Trim();
            if (!string.IsNullOrWhiteSpace(_emailSettings.SenderEmail) && 
                !_emailSettings.SmtpHost.Contains("gmail", StringComparison.OrdinalIgnoreCase))
            {
                senderAddress = _emailSettings.SenderEmail.Trim();
            }

            email.From.Add(new MailboxAddress(_emailSettings.SenderName, senderAddress));
            email.To.Add(MailboxAddress.Parse(toEmail.Trim()));
            email.Subject = subject;

            var builder = new BodyBuilder { HtmlBody = htmlMessage };
            email.Body = builder.ToMessageBody();

            using var smtp = new SmtpClient();
            // Aceptar certificados SSL/TLS estándar
            await smtp.ConnectAsync(_emailSettings.SmtpHost, _emailSettings.SmtpPort, SecureSocketOptions.StartTls);
            
            // Limpiar espacios en caso de que hayan copiado la contraseña de aplicación con espacios (ej. "abcd efgh ijkl mnop")
            var cleanPassword = _emailSettings.Password.Replace(" ", "").Trim();
            await smtp.AuthenticateAsync(_emailSettings.Username.Trim(), cleanPassword);
            await smtp.SendAsync(email);
            await smtp.DisconnectAsync(true);

            _logger.LogInformation("✓ Correo electrónico enviado exitosamente a {ToEmail} vía SMTP ({Host}).", toEmail, _emailSettings.SmtpHost);
        }

        private async Task SendViaApiAsync(string toEmail, string subject, string htmlMessage)
        {
            var client = _httpClientFactory.CreateClient();
            var apiKey = _emailSettings.ApiKey!.Trim();

            // Caso 1: API de Brevo (inicia normalmente con 'xkeysib-')
            if (apiKey.StartsWith("xkeysib-", StringComparison.OrdinalIgnoreCase) || 
                (_emailSettings.ApiUrl != null && _emailSettings.ApiUrl.Contains("brevo")))
            {
                var brevoUrl = !string.IsNullOrWhiteSpace(_emailSettings.ApiUrl) 
                    ? _emailSettings.ApiUrl 
                    : "https://api.brevo.com/v3/smtp/email";

                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Add("api-key", apiKey);

                var brevoPayload = new
                {
                    sender = new { name = _emailSettings.SenderName, email = "notificaciones@autonex.com" },
                    to = new[] { new { email = toEmail } },
                    subject = subject,
                    htmlContent = htmlMessage
                };

                var content = new StringContent(JsonSerializer.Serialize(brevoPayload), Encoding.UTF8, "application/json");
                var response = await client.PostAsync(brevoUrl, content);

                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("✓ Correo enviado exitosamente a {ToEmail} vía Brevo API.", toEmail);
                }
                else
                {
                    var responseBody = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Error al enviar correo vía Brevo API: {Status} - {Body}", response.StatusCode, responseBody);
                }
                return;
            }

            // Caso 2: API de Resend (inicia típicamente con 're_')
            client.DefaultRequestHeaders.Clear();
            client.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");

            // Para cuentas gratuitas de Resend se requiere 'onboarding@resend.dev' como remitente
            var sender = _emailSettings.SenderEmail.Contains("@resend.dev") 
                ? _emailSettings.SenderEmail 
                : "onboarding@resend.dev";

            var resendPayload = new
            {
                from = $"{_emailSettings.SenderName} <{sender}>",
                to = new[] { toEmail },
                subject = subject,
                html = htmlMessage
            };

            var resendUrl = !string.IsNullOrWhiteSpace(_emailSettings.ApiUrl) 
                ? _emailSettings.ApiUrl 
                : "https://api.resend.com/emails";

            var resendContent = new StringContent(JsonSerializer.Serialize(resendPayload), Encoding.UTF8, "application/json");
            var resendResponse = await client.PostAsync(resendUrl, resendContent);

            if (resendResponse.IsSuccessStatusCode)
            {
                _logger.LogInformation("✓ Correo enviado exitosamente a {ToEmail} vía Resend API.", toEmail);
            }
            else
            {
                var resendResponseBody = await resendResponse.Content.ReadAsStringAsync();
                _logger.LogError("Error al enviar correo vía Resend API: {Status} - {Body}", resendResponse.StatusCode, resendResponseBody);
            }
        }

        public async Task SendPasswordResetEmailAsync(string toEmail, string resetLink, string? verificationCode = null)
        {
            var subject = "AUTONEX - Código y Enlace de Recuperación de Contraseña";
            
            // Generar código numérico representativo si no fue provisto
            var displayCode = verificationCode ?? (Math.Abs(toEmail.GetHashCode()) % 900000 + 100000).ToString();

            var body = $@"
            <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 25px; border: 1px solid #e2e8f0; border-radius: 8px; background-color: #ffffff;'>
                <div style='text-align: center; padding-bottom: 20px; border-bottom: 2px solid #1e40af;'>
                    <h2 style='color: #1e40af; margin: 0; font-size: 24px;'>AUTONEX - Mantenimiento Automotriz</h2>
                    <p style='color: #64748b; font-size: 13px; margin-top: 5px;'>Módulo AA01: Autenticación Segura y Recuperación de Cuenta</p>
                </div>
                
                <div style='padding: 25px 0;'>
                    <p style='font-size: 16px; color: #1e293b; font-weight: bold;'>Estimado/a usuario,</p>
                    <p style='font-size: 14px; color: #475569; line-height: 1.6;'>
                        Hemos recibido una solicitud para restablecer la contraseña de su cuenta en la plataforma AUTONEX.
                    </p>

                    <!-- Caja destacada con el Código de Seguridad de 6 dígitos -->
                    <div style='background-color: #eff6ff; border: 1px solid #bfdbfe; border-radius: 6px; padding: 18px; text-align: center; margin: 25px 0;'>
                        <p style='margin: 0; font-size: 13px; color: #1e40af; font-weight: 600;'>SU CÓDIGO DE RECUPERACIÓN DE SEGURIDAD:</p>
                        <div style='font-size: 32px; font-weight: bold; letter-spacing: 6px; color: #1e40af; margin: 8px 0;'>
                            {displayCode}
                        </div>
                        <p style='margin: 0; font-size: 11px; color: #64748b;'>Válido por tiempo limitado para su cuenta.</p>
                    </div>

                    <p style='font-size: 14px; color: #475569; line-height: 1.6;'>
                        También puede restablecer su contraseña directamente con un solo clic haciendo clic en el siguiente botón:
                    </p>

                    <div style='text-align: center; margin: 25px 0;'>
                        <a href='{resetLink}' style='background-color: #1e40af; color: #ffffff; padding: 14px 30px; text-decoration: none; border-radius: 6px; font-weight: bold; display: inline-block; font-size: 15px;'>
                            Restablecer mi Contraseña
                        </a>
                    </div>

                    <p style='font-size: 12px; color: #64748b; margin-top: 20px;'>
                        Si el botón no funciona, copie y pegue la siguiente URL en su navegador:
                    </p>
                    <p style='word-break: break-all; font-size: 11px; color: #1e40af; background-color: #f8fafc; padding: 10px; border: 1px solid #e2e8f0; border-radius: 4px;'>
                        {resetLink}
                    </p>

                    <p style='font-size: 12px; color: #dc2626; margin-top: 25px; border-top: 1px solid #f1f5f9; padding-top: 15px;'>
                        * Si usted no solicitó restablecer su clave, puede ignorar este mensaje de forma segura. Su contraseña actual no sufrirá cambios.
                    </p>
                </div>

                <div style='text-align: center; padding-top: 20px; border-top: 1px solid #e2e8f0; font-size: 12px; color: #94a3b8;'>
                    <p>&copy; {DateTime.UtcNow.Year} AUTONEX Servicios Automotrices. Todos los derechos reservados.</p>
                </div>
            </div>";

            await SendEmailAsync(toEmail, subject, body);
        }
    }
}
