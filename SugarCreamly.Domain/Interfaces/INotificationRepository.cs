using SugarCreamly.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SugarCreamly.Domain.Interfaces
{
    public interface INotificationRepository
    {
        Task CreateAsync(NotificationLog log);
        Task<List<NotificationLog>> GetAllAsync();

    }
}
