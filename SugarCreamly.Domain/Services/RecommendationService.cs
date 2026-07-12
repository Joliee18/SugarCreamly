using SugarCreamly.Domain.Entities;
using SugarCreamly.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SugarCreamly.Domain.Services
{
    public class RecommendationService:IRecommendationService
    {
        private readonly IRecipeRepository _recipeRepo;
        private readonly IProductRepository _productRepo;

        public RecommendationService(IRecipeRepository recipeRepo, IProductRepository productRepo)
        {
            _recipeRepo = recipeRepo;
            _productRepo = productRepo;
        }

        public async Task<List<string>> RecommendRecipeIdsAsync(string customerId, int maxResults = 5)
        {
            // Impl simple: devolver las primeras N recetas
            // En la capa infra podrías implementar un motor ML o heurísticas
            var result = new List<string>();

            // Intentamos obtener algunas recetas (siempre asíncronas — la infra define cómo)
            // Nota: aquí asumimos que se puede obtener IDs desde la infra; si no, cambiar la implementación
            var r = await _recipeRepo.GetByIdAsync("dummy"); // placeholder (se podrá cambiar)
            // Como fallback, devolver lista vacía
            return result;
        }

        public async Task<IEnumerable<Product>> GetRecommendedProductsAsync(string userId)
        {
            var all = await _productRepo.GetAllAsync();
            // Implementación sencilla: devolver los primeros 3 como recomendación
            return all.Take(3);
        }
    }
}
