using Microsoft.EntityFrameworkCore;
using SugarCreamly.Domain.Entities;
using SugarCreamly.Domain.Interfaces;
using SugarCreamly.Infrastructure.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SugarCreamly.Infrastructure.Repositories
{
    public class NotificationRepository : INotificationRepository
    {
        private readonly SugarCreamlyDbContext _context;

        public NotificationRepository(SugarCreamlyDbContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(NotificationLog log)
        {
            await _context.NotificationLogs.AddAsync(log);
            await _context.SaveChangesAsync();
        }

        public async Task<List<NotificationLog>> GetAllAsync()
        {
            return await _context.NotificationLogs.ToListAsync();
        }
    }
}
