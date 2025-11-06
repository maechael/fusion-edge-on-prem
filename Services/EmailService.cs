using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace BlazorDesktopApp.Services
{
    public class EmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task<bool> SendEmailAsync(string toEmail, string subject, string htmlContent)
        {
            try
            {
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(
                    _config["Smtp:FromName"],
                    _config["Smtp:Username"]
                ));
                message.To.Add(MailboxAddress.Parse(toEmail));
                message.Subject = subject;

                var builder = new BodyBuilder { HtmlBody = htmlContent };
                message.Body = builder.ToMessageBody();

                using var smtp = new SmtpClient();

                var host = _config["Smtp:Host"];
                var port = int.Parse(_config["Smtp:Port"]);

                await smtp.ConnectAsync(host, port, SecureSocketOptions.StartTls);
                await smtp.AuthenticateAsync(_config["Smtp:Username"], _config["Smtp:Password"]);

                await smtp.SendAsync(message);
                await smtp.DisconnectAsync(true);

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[EmailService] Error sending email: {ex.Message}");
                return false;
            }
        }
    }
}
