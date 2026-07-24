using SugarCreamly.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SugarCreamly.Domain.Interfaces
{
    public interface INotificationService
    {
        Task<IEnumerable<NotificationLog>> GetSentNotificationsAsync();
        Task SendEmailAsync(string to, string subject, string body);
        Task SendSmsAsync(string number, string message);
        Task SendAdminAlertAsync(string subject, string message);
    }
}
