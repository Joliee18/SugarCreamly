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

        public async Task<string> CreateCustomizedProductAsync(string productId, List<string> ingredientIds)
        {
            // 1. Obtener producto base
            var baseProduct = await _products.GetByIdAsync(productId);
            if (baseProduct == null)
                throw new Exception("Producto base no encontrado.");

            // 2. Obtener ingredientes seleccionados
            var ingredients = await _ingredientRepo.GetByIdsAsync(ingredientIds);

            // 3. Calcular precio total
            decimal totalPrice = baseProduct.BasePrice + ingredients.Sum(i => i.Price);

            // 4. Calcular tiempo de preparación
            int prepTime = ingredients.Sum(i => i.PrepTime);

            // 5. Crear un nuevo PRODUCTO personalizado (tu “ticket”)
            var customizedProduct = new Product
            {
                Id = Guid.NewGuid().ToString(),
                Name = $"{baseProduct.Name} Personalizado",
                Description = $"Producto personalizado basado en {baseProduct.Name}",
                BasePrice = totalPrice,
                Ingredients = ingredients,
                PreparationTime = prepTime
            };

            // 6. Guardarlo en BD
            await _products.CreateAsync(customizedProduct);

            // 7. Devolver ID del "ticket"
            return customizedProduct.Id;
        }

    }
}
