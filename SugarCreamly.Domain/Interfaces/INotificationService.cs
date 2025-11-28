using SugarCreamly.Domain.Entities;

namespace SugarCreamly.Domain.Interfaces
{
    public interface INotificationService
    {
        Task NotifyOrderStatusChangeAsync(Order order, string newStatus);
        Task SendEmailAsync(string to, string subject, string body);
        //Task SendSmsAsync(string phone, string message);
        Task<List<NotificationLog>> GetSentNotificationsAsync();

    }
}
