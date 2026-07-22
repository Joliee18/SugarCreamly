using SugarCreamly.Domain.Entities;
using SugarCreamly.Domain.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace SugarCreamly.Orders.API.Clients
{
    public class HttpInventoryClient : IInventoryService
    {
        private readonly HttpClient _httpClient;

        public HttpInventoryClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<bool> TryReserveIngredientsAsync(IEnumerable<(string ingredientId, double quantity)> requirements)
        {
            var reqList = requirements.Select(r => new { IngredientId = r.ingredientId, Quantity = r.quantity }).ToList();
            var response = await _httpClient.PostAsJsonAsync("api/inventoryapi/consume", reqList);
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<bool>();
            }
            return false;
        }

        public async Task ReplenishAsync(string ingredientId, double quantity)
        {
            await _httpClient.PostAsJsonAsync("api/inventoryapi/replenish", new { IngredientId = ingredientId, Quantity = quantity });
        }

        public async Task<List<InventoryItem>> GetAllInventoryAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<InventoryItem>>("api/inventoryapi") ?? new List<InventoryItem>();
        }

        public async Task<InventoryItem?> GetInventoryItemByIdAsync(string id)
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<InventoryItem>($"api/inventoryapi/{id}");
            }
            catch
            {
                return null;
            }
        }

        public async Task AddInventoryItemAsync(InventoryItem item)
        {
            await _httpClient.PostAsJsonAsync("api/inventoryapi", item);
        }

        public async Task DeleteInventoryItemAsync(string id)
        {
            await _httpClient.DeleteAsync($"api/inventoryapi/{id}");
        }

        public async Task UpdateInventoryItemAsync(string id, double quantity, double minimumStock)
        {
            await _httpClient.PutAsJsonAsync("api/inventoryapi", new { Id = id, Quantity = quantity, MinimumStock = minimumStock });
        }
    }
}
