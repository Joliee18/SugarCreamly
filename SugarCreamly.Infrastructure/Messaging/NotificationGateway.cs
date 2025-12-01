using SugarCreamly.Domain.Entities;
using SugarCreamly.Domain.Interfaces;
using SugarCreamly.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SugarCreamly.Infrastructure.Messaging
{
    public class NotificationGateway
    {
        private readonly INotificationService _email;
        private readonly INotificationRepository _logRepository;

        public NotificationGateway(
            INotificationService email,
            INotificationRepository logRepository)
        {
            _email = email;
            _logRepository = logRepository;
        }

        public async Task NotifyEmail(string to, string subject, string message)
        {
            await _email.SendEmailAsync(to, subject, message);

            await _logRepository.CreateAsync(new NotificationLog
            {
                Channel = "Email",
                Destination = to,
                Message = message,
                SentAt = DateTime.UtcNow
            });
        }
    }
}
