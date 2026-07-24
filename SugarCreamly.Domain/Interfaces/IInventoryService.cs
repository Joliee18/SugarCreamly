using SugarCreamly.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SugarCreamly.Domain.Interfaces
{
    public interface IInventoryService
    {
        Task<ConsumeResponse> TryReserveIngredientsAsync(IEnumerable<(string ingredientId, double quantity)> requirements);
        Task ReplenishAsync(string ingredientId, double quantity);
        Task<List<InventoryItem>> GetAllInventoryAsync();
        Task<InventoryItem?> GetInventoryItemByIdAsync(string id);      
        Task AddInventoryItemAsync(InventoryItem item);
        Task DeleteInventoryItemAsync(string id);
        Task UpdateInventoryItemAsync(string id, double quantity, double minimumStock);
    }
}
