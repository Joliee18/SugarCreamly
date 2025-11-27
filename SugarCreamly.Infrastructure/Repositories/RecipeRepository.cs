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
    public class RecipeRepository:IRecipeRepository
    {
        private readonly IMongoCollection<Recipe> _collection;

        public RecipeRepository(MongoDbContext context)
        {
            _collection = context.GetCollection<Recipe>(MongoCollections.Recipes);
        }

        public async Task<List<Recipe>> GetAllAsync()
        {
            return await _collection.Find(_ => true).ToListAsync();
        }

        public async Task<Recipe?> GetByIdAsync(string id)
        {
            return await _collection.Find(r => r.Id == id).FirstOrDefaultAsync();
        }

        public async Task CreateAsync(Recipe recipe)
        {
            await _collection.InsertOneAsync(recipe);
        }

        public async Task UpdateAsync(Recipe recipe)
        {
            await _collection.ReplaceOneAsync(r => r.Id == recipe.Id, recipe);
        }

        public async Task DeleteAsync(string id)
        {
            await _collection.DeleteOneAsync(r => r.Id == id);
        }
    }
}
