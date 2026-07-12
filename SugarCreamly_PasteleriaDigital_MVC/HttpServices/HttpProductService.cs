using SugarCreamly.Domain.Entities;
using SugarCreamly.Domain.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace SugarCreamly_PasteleriaDigital_MVC.HttpServices
{
    public class HttpProductService : IProductService
    {
        private readonly HttpClient _httpClient;

        public HttpProductService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<Product>> GetAllProductsAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<Product>>("api/productsapi") ?? new List<Product>();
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

        public async Task CreateProductAsync(Product product)
        {
            await _httpClient.PostAsJsonAsync("api/productsapi", product);
        }

        public async Task UpdateProductAsync(Product product)
        {
            await _httpClient.PutAsJsonAsync("api/productsapi", product);
        }

        public async Task<List<Ingredient>> GetAllIngredientsAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<Ingredient>>("api/productsapi/ingredients") ?? new List<Ingredient>();
        }

        public async Task<List<Product>> GetProductsByIdsAsync(List<string> ids)
        {
            var all = await GetAllProductsAsync();
            return all.Where(p => ids.Contains(p.Id)).ToList();
        }

        public async Task<string> CreateCustomizedProductAsync(string productId, List<string> ingredientIds)
        {
            var response = await _httpClient.PostAsJsonAsync("api/productsapi/custom", new 
            { 
                ProductId = productId, 
                SelectedIngredientIds = ingredientIds 
            });
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }
    }
}
