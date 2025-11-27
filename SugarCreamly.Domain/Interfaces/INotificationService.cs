using SugarCreamly.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SugarCreamly.Domain.Interfaces
{
    public interface INotificationService
    {
        Task<List<NotificationLog>> GetSentNotificationsAsync();

        Task NotifyOrderStatusChangeAsync(Order order, string newStatus);
        Task SendEmailAsync(string to, string subject, string body);
        Task SendSmsAsync(string phone, string message);
    }
}
