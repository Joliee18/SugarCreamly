using Microsoft.Extensions.Options;
using MongoDB.Driver;
using SugarCreamly.Domain.Entities;
using SugarCreamly.Infrastructure.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SugarCreamly.Infrastructure.Data
{
    public class MongoDbContext
    {
        private readonly IMongoDatabase _database;

        public MongoDbContext(IOptions<MongoSettings> settings)
        {
            var client = new MongoClient(settings.Value.ConnectionString);
            _database = client.GetDatabase(settings.Value.Database);
        }

        public IMongoCollection<T> GetCollection<T>(string name)
        {
            return _database.GetCollection<T>(name);
        }
        // Colecciones existentes
        public IMongoCollection<Product> Products => _database.GetCollection<Product>("Products");
        public IMongoCollection<Order> Orders => _database.GetCollection<Order>("Orders");
        public IMongoCollection<InventoryItem> InventoryItems => _database.GetCollection<InventoryItem>("InventoryItems");

        // 🔹 Agrega esta línea
        public IMongoCollection<NotificationLog> NotificationLogs => _database.GetCollection<NotificationLog>("NotificationLogs");
    }
}
