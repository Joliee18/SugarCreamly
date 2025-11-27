using MongoDB.Driver;
using SugarCreamly.Domain.Entities;
using SugarCreamly.Domain.Interfaces;
using SugarCreamly.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SugarCreamly.Infrastructure.Repositories
{
    public class NotificationRepository:INotificationRepository
    {
        private readonly IMongoCollection<NotificationLog> _collection;

        public NotificationRepository(MongoDbContext context)
        {
            _collection = context.GetCollection<NotificationLog>(MongoCollections.Notifications);
        }

        public async Task<List<NotificationLog>> GetAllAsync()
        {
            return await _collection.Find(_ => true).ToListAsync();
        }

        public async Task CreateAsync(NotificationLog log)
        {
            await _collection.InsertOneAsync(log);
        }
    }
}
