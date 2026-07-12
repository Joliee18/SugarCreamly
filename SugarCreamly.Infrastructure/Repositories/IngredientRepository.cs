using Microsoft.EntityFrameworkCore;
using SugarCreamly.Domain.Entities;
using SugarCreamly.Domain.Interfaces;
using SugarCreamly.Infrastructure.Data;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SugarCreamly.Infrastructure.Repositories
{
    public class IngredientRepository : IIngredientRepository
    {
        private readonly SugarCreamlyDbContext _context;

        public IngredientRepository(SugarCreamlyDbContext context)
        {
            _context = context;
        }

        public async Task<List<Ingredient>> GetAllAsync()
        {
            return await _context.Ingredients.ToListAsync();
        }

        public async Task<Ingredient?> GetByIdAsync(string id)
        {
            return await _context.Ingredients.FirstOrDefaultAsync(i => i.Id == id);
        }

        public async Task CreateAsync(Ingredient ingredient)
        {
            await _context.Ingredients.AddAsync(ingredient);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Ingredient ingredient)
        {
            _context.Ingredients.Update(ingredient);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(string id)
        {
            var ingredient = await GetByIdAsync(id);
            if (ingredient != null)
            {
                _context.Ingredients.Remove(ingredient);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Ingredient>> GetByIdsAsync(List<string> ids)
        {
            if (ids == null || ids.Count == 0)
                return new List<Ingredient>();

            return await _context.Ingredients.Where(i => ids.Contains(i.Id)).ToListAsync();
        }
    }
}
