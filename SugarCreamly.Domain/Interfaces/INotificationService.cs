using SugarCreamly.Domain.Entities;

namespace SugarCreamly.Domain.Interfaces
{
    public interface INotificationService
    {
        Task SendContactMessageAsync(string name, string email, string subject, string message);
    }
}
