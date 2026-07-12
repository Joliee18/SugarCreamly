using SugarCreamly.Domain.Entities;
using SugarCreamly.Domain.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SugarCreamly_PasteleriaDigital_MVC.HttpServices
{
    public class HttpRecommendationService : IRecommendationService
    {
        private readonly IProductService _productService;

        public HttpRecommendationService(IProductService productService)
        {
            _productService = productService;
        }

        public async Task<IEnumerable<Product>> GetRecommendedProductsAsync(string customerId)
        {
            // Retorna los primeros 3 productos del catálogo como recomendaciones
            var products = await _productService.GetAllProductsAsync();
            return products.Take(3).ToList();
        }

        public Task<List<string>> RecommendRecipeIdsAsync(string customerId, int maxResults = 5)
        {
            return Task.FromResult(new List<string>());
        }
    }
}
