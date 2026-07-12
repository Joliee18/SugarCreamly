using Microsoft.EntityFrameworkCore;
using SugarCreamly.Domain.Entities;
using SugarCreamly.Domain.Interfaces;
using SugarCreamly.Infrastructure.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SugarCreamly.Infrastructure.Repositories
{
    public class RecipeRepository : IRecipeRepository
    {
        private readonly SugarCreamlyDbContext _context;

        public RecipeRepository(SugarCreamlyDbContext context)
        {
            _context = context;
        }

        public async Task<List<Recipe>> GetAllAsync()
        {
            return await _context.Recipes.ToListAsync();
        }

        public async Task<Recipe?> GetByIdAsync(string id)
        {
            return await _context.Recipes.FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task CreateAsync(Recipe recipe)
        {
            await _context.Recipes.AddAsync(recipe);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Recipe recipe)
        {
            _context.Recipes.Update(recipe);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(string id)
        {
            var recipe = await GetByIdAsync(id);
            if (recipe != null)
            {
                _context.Recipes.Remove(recipe);
                await _context.SaveChangesAsync();
            }
        }
    }
}
