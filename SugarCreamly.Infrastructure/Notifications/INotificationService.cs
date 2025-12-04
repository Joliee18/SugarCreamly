using SugarCreamly.Domain.Entities;

namespace SugarCreamly.Domain.Interfaces
{
    public interface INotificationService
    {
        Task<IEnumerable<NotificationLog>> GetSentNotificationsAsync();
        Task SendEmailAsync(string to, string subject, string body);

    }
}
