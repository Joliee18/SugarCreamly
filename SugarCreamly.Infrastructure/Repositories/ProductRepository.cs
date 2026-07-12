using Microsoft.EntityFrameworkCore;
using SugarCreamly.Domain.Entities;
using SugarCreamly.Domain.Interfaces;
using SugarCreamly.Infrastructure.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SugarCreamly.Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly SugarCreamlyDbContext _context;

        public ProductRepository(SugarCreamlyDbContext context)
        {
            _context = context;
        }

        public async Task<List<Product>> GetAllAsync()
        {
            return await _context.Products
                .Include(p => p.Ingredients)
                .ToListAsync();
        }

        public async Task<Product?> GetByIdAsync(string id)
        {
            return await _context.Products
                .Include(p => p.Ingredients)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task CreateAsync(Product product)
        {
            // Para evitar que EF Core intente volver a crear ingredientes que ya existen en la base de datos:
            if (product.Ingredients != null && product.Ingredients.Count > 0)
            {
                var trackedIngredients = new List<Ingredient>();
                foreach (var ingredient in product.Ingredients)
                {
                    var tracked = await _context.Ingredients.FindAsync(ingredient.Id);
                    if (tracked != null)
                    {
                        trackedIngredients.Add(tracked);
                    }
                    else
                    {
                        trackedIngredients.Add(ingredient);
                    }
                }
                product.Ingredients = trackedIngredients;
            }

            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Product product)
        {
            _context.Products.Update(product);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(string id)
        {
            var product = await GetByIdAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }
        }
    }
}
