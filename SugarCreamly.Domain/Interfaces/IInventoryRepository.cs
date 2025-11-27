using SugarCreamly.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SugarCreamly.Domain.Interfaces
{
    public interface IInventoryRepository
    {
        Task<List<InventoryItem>> GetAllAsync();
        Task<InventoryItem?> GetByIdAsync(string id);
        Task<InventoryItem?> GetByIngredientIdAsync(string ingredientId);
        Task CreateAsync(InventoryItem item);
        Task UpdateAsync(InventoryItem item);
        Task DeleteAsync(string id);
    }
}
