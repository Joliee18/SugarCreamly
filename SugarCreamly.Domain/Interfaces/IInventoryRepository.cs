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
        Task<InventoryItem?> GetByIngredientIdAsync(string ingredientId);
        Task UpdateAsync(InventoryItem item);
        Task CreateAsync(InventoryItem item);
    }
}
