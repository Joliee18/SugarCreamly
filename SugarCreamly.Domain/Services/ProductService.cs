using SugarCreamly.Domain.Entities;
using SugarCreamly.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SugarCreamly.Domain.Services
{
    public class ProductService:IProductService
    {
        private readonly IIngredientRepository _ingredientRepo;
        private readonly IProductRepository _products;
        private readonly IRecipeRepository _recipes;

        public ProductService(IProductRepository products,
                              IRecipeRepository recipes,
                              IIngredientRepository ingredientRepo)
        {
            _products = products;
            _recipes = recipes;
            _ingredientRepo = ingredientRepo; // ⭐ lo agregamos
        }

        public async Task<List<Ingredient>> GetAllIngredientsAsync()
        {
            return await _ingredientRepo.GetAllAsync();
        }

        public async Task CreateProductAsync(Product product) => await _products.CreateAsync(product);

        public async Task<List<Product>> GetAllProductsAsync() => await _products.GetAllAsync();

        public async Task<Product?> GetProductByIdAsync(string id) => await _products.GetByIdAsync(id);

        public async Task UpdateProductAsync(Product product) => await _products.UpdateAsync(product);
        public async Task<List<Product>> GetProductsByIdsAsync(List<string> ids)
        {
            var result = new List<Product>();

            foreach (var id in ids)
            {
                var product = await _products.GetByIdAsync(id);
                if (product != null)
                    result.Add(product);
            }

            return result;
        }
    }
}
