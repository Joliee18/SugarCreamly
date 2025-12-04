using SugarCreamly.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SugarCreamly.Domain.Interfaces
{
    public interface IProductService
    {
        Task<List<Product>> GetAllProductsAsync();
        Task<Product?> GetProductByIdAsync(string id);
        Task CreateProductAsync(Product product);
        Task UpdateProductAsync(Product product);
        Task<List<Ingredient>> GetAllIngredientsAsync();
        Task<List<Product>> GetProductsByIdsAsync(List<string> ids);
        Task<string> CreateCustomizedProductAsync(string productId, List<string> ingredientIds);
    }
}
