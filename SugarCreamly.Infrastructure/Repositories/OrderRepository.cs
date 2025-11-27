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
    public class OrderRepository: IOrderRepository
    {
        private readonly IMongoCollection<Order> _collection;

        public OrderRepository(MongoDbContext context)
        {
            _collection = context.GetCollection<Order>(MongoCollections.Orders);
        }

        public async Task<List<Order>> GetAllAsync()
        {
            return await _collection.Find(_ => true).ToListAsync();
        }

        public async Task<Order?> GetByIdAsync(string id)
        {
            return await _collection.Find(o => o.Id == id).FirstOrDefaultAsync();
        }

        public async Task CreateAsync(Order order)
        {
            await _collection.InsertOneAsync(order);
        }

        public async Task UpdateAsync(Order order)
        {
            await _collection.ReplaceOneAsync(o => o.Id == order.Id, order);
        }

        public async Task DeleteAsync(string id)
        {
            await _collection.DeleteOneAsync(o => o.Id == id);
        }
    }
}
