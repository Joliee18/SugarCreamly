using Microsoft.EntityFrameworkCore;
using SugarCreamly.Domain.Entities;
using SugarCreamly.Domain.Interfaces;
using SugarCreamly.Infrastructure.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SugarCreamly.Infrastructure.Repositories
{
    public class InventoryRepository : IInventoryRepository
    {
        private readonly SugarCreamlyDbContext _context;

        public InventoryRepository(SugarCreamlyDbContext context)
        {
            _context = context;
        }

        public async Task<List<InventoryItem>> GetAllAsync()
        {
            return await _context.InventoryItems.ToListAsync();
        }

        public async Task<InventoryItem?> GetByIngredientIdAsync(string ingredientId)
        {
            return await _context.InventoryItems.FirstOrDefaultAsync(item => item.IngredientId == ingredientId);
        }

        public async Task<InventoryItem?> GetByIdAsync(string id)
        {
            return await _context.InventoryItems.FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task CreateAsync(InventoryItem item)
        {
            await _context.InventoryItems.AddAsync(item);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(InventoryItem item)
        {
            _context.InventoryItems.Update(item);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(string id)
        {
            var item = await GetByIdAsync(id);
            if (item != null)
            {
                _context.InventoryItems.Remove(item);
                await _context.SaveChangesAsync();
            }
        }
    }
}
