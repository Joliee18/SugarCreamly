using MongoDB.Driver;
using SugarCreamly.Domain.CompositePattern;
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
    public class IngredientRepository:IIngredientRepository
    {

        private readonly IMongoCollection<Ingredient> _collection;

        public IngredientRepository(MongoDbContext db)
        {
            _collection = db.GetCollection<Ingredient>("Ingredients");
        }

        public async Task<List<Ingredient>> GetAllAsync()
        {
            return await _collection.Find(_ => true).ToListAsync();
        }

        public async Task<Ingredient?> GetByIdAsync(string id)
        {
            return await _collection.Find(i => i.Id == id).FirstOrDefaultAsync();
        }

        public async Task CreateAsync(Ingredient ingredient)
        {
            await _collection.InsertOneAsync(ingredient);
        }

        public async Task UpdateAsync(Ingredient ingredient)
        {
            await _collection.ReplaceOneAsync(i => i.Id == ingredient.Id, ingredient);
        }

        public async Task DeleteAsync(string id)
        {
            await _collection.DeleteOneAsync(i => i.Id == id);
        }
    }
}
