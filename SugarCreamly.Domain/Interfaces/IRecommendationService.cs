using SugarCreamly.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SugarCreamly.Domain.Interfaces
{
    public interface IRecommendationService
    {
        Task<IEnumerable<Product>> GetRecommendedProductsAsync(string userId);
        Task<List<string>> RecommendRecipeIdsAsync(string customerId, int maxResults = 5);
    }
}
