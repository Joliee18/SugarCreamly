using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Mail;
using SugarCreamly.Domain.Interfaces;
using SugarCreamly.Infrastructure.Configuration;

namespace SugarCreamly.Infrastructure.Messaging
{
    public class EmailProvider : IEmailProvider
    {
        private readonly SendGridSettings _settings;

        public EmailProvider(IOptions<SendGridSettings> settings)
        {
            _settings = settings.Value;
        }

        public async Task SendEmailAsync(string to, string subject, string message)
        {
            bool isHtml = message.Contains("<") && message.Contains(">");
            var plainText = isHtml
                ? System.Net.WebUtility.HtmlDecode(System.Text.RegularExpressions.Regex.Replace(message, "<[^>]*>", ""))
                : message;
            var htmlContent = isHtml ? message : $"<p>{message}</p>";

            using var smtpClient = new SmtpClient(_settings.SmtpHost, _settings.SmtpPort)
            {
                Credentials = new NetworkCredential("apikey", _settings.ApiKey),
                EnableSsl = _settings.SmtpUseSsl,
                Timeout = 30000
            };

            using var mailMessage = new MailMessage
            {
                From = new MailAddress(_settings.FromEmail, _settings.FromName),
                Subject = subject,
                Body = htmlContent,
                IsBodyHtml = true
            };
            mailMessage.To.Add(to);

            await smtpClient.SendMailAsync(mailMessage);
        }
    }
}
