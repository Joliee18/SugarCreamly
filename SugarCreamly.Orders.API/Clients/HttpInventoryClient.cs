using SugarCreamly.Domain.Entities;
using SugarCreamly.Domain.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SugarCreamly.Orders.API.Clients
{
    public class HttpInventoryClient : IInventoryService
    {
        public Task<bool> TryReserveIngredientsAsync(IEnumerable<(string ingredientId, double quantity)> requirements)
        {
            // En una arquitectura distribuida, este cliente llamará por HTTP a Inventory.API
            return Task.FromResult(true);
        }

        public Task ReplenishAsync(string ingredientId, double quantity) => Task.CompletedTask;
        public Task<List<InventoryItem>> GetAllInventoryAsync() => Task.FromResult(new List<InventoryItem>());
        public Task<InventoryItem?> GetInventoryItemByIdAsync(string id) => Task.FromResult<InventoryItem?>(null);
        public Task AddInventoryItemAsync(InventoryItem item) => Task.CompletedTask;
        public Task DeleteInventoryItemAsync(string id) => Task.CompletedTask;
        public Task UpdateInventoryItemAsync(string id, double quantity, double minimumStock) => Task.CompletedTask;
    }
}
