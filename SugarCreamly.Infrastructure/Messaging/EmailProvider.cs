using Microsoft.Extensions.Options;
using SendGrid;
using SendGrid.Helpers.Mail;
using SugarCreamly.Domain.Entities;
using SugarCreamly.Domain.Interfaces;
using SugarCreamly.Infrastructure.Configuration;
using SugarCreamly.Infrastructure.Repositories;

namespace SugarCreamly.Infrastructure.Messaging
{
    public class EmailProvider : IEmailProvider
    {
        private readonly SendGridSettings _settings;
        private readonly SendGridClient _client;
        


        public EmailProvider(IOptions<SendGridSettings> settings)
        {
            _settings = settings.Value;
            _client = new SendGridClient(_settings.ApiKey);            
        }

        public async Task SendEmailAsync(string to, string subject, string message)
        {
            var from = new EmailAddress(_settings.FromEmail, _settings.FromName);
            var toEmail = new EmailAddress(to);

            var msg = MailHelper.CreateSingleEmail(
                from,
                toEmail,
                subject,
                message,
                $"<p>{message}</p>"
            );

            await _client.SendEmailAsync(msg);
        }

    }
}
