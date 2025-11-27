using SugarCreamly.Domain.Entities;

namespace SugarCreamly.Domain.Interfaces
{
    public interface INotificationRepository
    {
        Task CreateAsync(NotificationLog log);
        Task<List<NotificationLog>> GetAllAsync();
    }
}
