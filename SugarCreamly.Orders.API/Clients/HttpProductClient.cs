using SugarCreamly.Domain.Entities;
using SugarCreamly.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace SugarCreamly.Orders.API.Clients
{
    public class HttpProductClient : IProductService
    {
        private readonly HttpClient _httpClient;

        public HttpProductClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<Product?> GetProductByIdAsync(string id)
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<Product>($"api/productsapi/{id}");
            }
            catch
            {
                return null;
            }
        }

        public async Task<List<Product>> GetAllProductsAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<Product>>("api/productsapi") ?? new List<Product>();
        }

        public async Task<List<Ingredient>> GetAllIngredientsAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<Ingredient>>("api/productsapi/ingredients") ?? new List<Ingredient>();
        }

        public async Task<List<Product>> GetProductsByIdsAsync(List<string> ids)
        {
            var list = new List<Product>();
            foreach (var id in ids)
            {
                var p = await GetProductByIdAsync(id);
                if (p != null) list.Add(p);
            }
            return list;
        }

        public async Task<string> CreateCustomizedProductAsync(string productId, List<string> ingredientIds)
        {
            var response = await _httpClient.PostAsJsonAsync("api/productsapi/custom", new { ProductId = productId, SelectedIngredientIds = ingredientIds });
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsStringAsync() ?? string.Empty;
            }
            throw new Exception("Error al crear producto personalizado remoto.");
        }

        public Task CreateProductAsync(Product product) => throw new NotImplementedException();
        public Task UpdateProductAsync(Product product) => throw new NotImplementedException();
    }
}
