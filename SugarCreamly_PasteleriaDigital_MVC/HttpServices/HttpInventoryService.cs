using SugarCreamly.Domain.Entities;
using SugarCreamly.Domain.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace SugarCreamly_PasteleriaDigital_MVC.HttpServices
{
    public class HttpInventoryService : IInventoryService
    {
        private readonly HttpClient _httpClient;

        public HttpInventoryService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<InventoryItem>> GetAllInventoryAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<InventoryItem>>("api/inventory") ?? new List<InventoryItem>();
        }

        public async Task<InventoryItem?> GetInventoryItemByIdAsync(string id)
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<InventoryItem>($"api/inventory/{id}");
            }
            catch
            {
                return null;
            }
        }

        public async Task AddInventoryItemAsync(InventoryItem item)
        {
            await _httpClient.PostAsJsonAsync("api/inventory", item);
        }

        public async Task DeleteInventoryItemAsync(string id)
        {
            await _httpClient.DeleteAsync($"api/inventory/{id}");
        }

        public async Task UpdateInventoryItemAsync(string id, double quantity, double minimumStock)
        {
            await _httpClient.PutAsJsonAsync("api/inventory", new
            {
                Id = id,
                Quantity = quantity,
                MinimumStock = minimumStock
            });
        }

        public async Task<ConsumeResponse> TryReserveIngredientsAsync(IEnumerable<(string ingredientId, double quantity)> requirements)
        {
            var reqList = requirements.Select(r => new { r.ingredientId, r.quantity }).ToList();
            var response = await _httpClient.PostAsJsonAsync("api/inventory/consume", reqList);
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<ConsumeResponse>() ?? new ConsumeResponse { Success = false, Message = "Respuesta vacía del servidor" };
            }
            return new ConsumeResponse { Success = false, Message = $"Error HTTP: {response.StatusCode}" };
        }

        public async Task ReplenishAsync(string ingredientId, double quantity)
        {
            await _httpClient.PostAsJsonAsync("api/inventory/replenish", new { IngredientId = ingredientId, Quantity = quantity });
        }
    }
}
