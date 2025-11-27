using MongoDB.Driver;
using SugarCreamly.Domain.Entities;
using SugarCreamly.Domain.Interfaces;
using SugarCreamly.Infrastructure.Data;

namespace SugarCreamly.Infrastructure.Repositories
{
    public class NotificationRepository : INotificationRepository
    {
        private readonly IMongoCollection<NotificationLog> _collection;

        //public NotificationRepository(MongoDbContext ctx)
        //{
        //    _collection = ctx.NotificationLog;
        //}

        public async Task CreateAsync(NotificationLog log)
        {
            await _collection.InsertOneAsync(log);
        }

        public async Task<List<NotificationLog>> GetAllAsync()
        {
            return await _collection.Find(_ => true).ToListAsync();
        }
    }
}
