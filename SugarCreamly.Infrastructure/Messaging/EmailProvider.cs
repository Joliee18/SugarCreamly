using Microsoft.Extensions.Options;
using SendGrid;
using SendGrid.Helpers.Mail;
using SugarCreamly.Domain.Entities;
using SugarCreamly.Domain.Interfaces;
using SugarCreamly.Infrastructure.Configuration;
using SugarCreamly.Infrastructure.Repositories;

namespace SugarCreamly.Infrastructure.Messaging
{
    public class EmailProvider : INotificationService
    {
        private readonly SendGridSettings _settings;
        private readonly SendGridClient _client;
        private readonly NotificationRepository _logRepo;


        public EmailProvider(IOptions<SendGridSettings> settings, NotificationRepository logRepo)
        {
            _settings = settings.Value;
            _client = new SendGridClient(_settings.ApiKey);
            _logRepo = logRepo;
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

        public async Task NotifyOrderStatusChangeAsync(Order order, string newStatus)
        {
            var message = $"Tu pedido {order.Id} cambió a: {newStatus}.";
            // Enviar Email si existe
            if (!string.IsNullOrEmpty(order.CustomerEmail))
            {
                await SendEmailAsync(order.CustomerEmail, $"Pedido {order.Id} — {newStatus}", message);
            }

        }

        public async Task<List<NotificationLog>> GetSentNotificationsAsync()
        {
            return await _logRepo.GetAllAsync();
        }


    }
}
