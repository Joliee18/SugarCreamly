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
    public class InventoryRepository:IInventoryRepository
    {
        private readonly IMongoCollection<InventoryItem> _collection;

        public InventoryRepository(MongoDbContext context)
        {
            _collection = context.GetCollection<InventoryItem>(MongoCollections.Inventory);
        }

        public async Task<List<InventoryItem>> GetAllAsync()
        {
            return await _collection.Find(_ => true).ToListAsync();
        }
        public async Task<InventoryItem?> GetByIngredientIdAsync(string ingredientId)
        {
            return await _collection
                .Find(item => item.IngredientId == ingredientId)
                .FirstOrDefaultAsync();
        }


        public async Task<InventoryItem?> GetByIdAsync(string id)
        {
            return await _collection.Find(p => p.Id == id).FirstOrDefaultAsync();
        }

        public async Task CreateAsync(InventoryItem item)
        {
            await _collection.InsertOneAsync(item);
        }

        public async Task UpdateAsync(InventoryItem item)
        {
            await _collection.ReplaceOneAsync(x => x.Id == item.Id, item);
        }

        public async Task DeleteAsync(string id)
        {
            await _collection.DeleteOneAsync(x => x.Id == id);
        }
    }
}
