using MongoDB.Driver;
using SugarCreamly.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SugarCreamly.Infrastructure.Data
{
    public class DatabaseSeeder
    {
        private readonly IMongoCollection<Product> _products;
        private readonly IMongoCollection<Ingredient> _ingredients;

        public DatabaseSeeder(IMongoDatabase database)
        {
            _products = database.GetCollection<Product>("Products");
            _ingredients = database.GetCollection<Ingredient>("Ingredients");
        }

        public async Task SeedAsync()
        {
            await SeedProducts();
            await SeedIngredients();
        }

        private async Task SeedProducts()
        {
            if (await _products.CountDocumentsAsync(_ => true) > 0)
                return;

            var defaultProduct = new Product
            {
                Name = "Pastel Base Personalizable",
                Description = "Pastel básico para personalizar con ingredientes",
                BasePrice = 150
            };

            await _products.InsertOneAsync(defaultProduct);
        }

        private async Task SeedIngredients()
        {
            if (await _ingredients.CountDocumentsAsync(_ => true) > 0)
                return;

            var ingredients = new List<Ingredient>()
            {
                new() { Id = Guid.NewGuid().ToString(), Name = "Pan Vainilla", Price = 50, Category = "Base", PrepTime = 10, Type = "Sólido" },
                new() { Id = Guid.NewGuid().ToString(),  Name = "Pan Chocolate", Price = 55, Category = "Base", PrepTime = 10, Type = "Sólido" },
                new() { Id = Guid.NewGuid().ToString(),  Name = "Pan RedVelvet", Price = 57, Category = "Base", PrepTime = 10, Type = "Sólido" },
                new() { Id = Guid.NewGuid().ToString(),  Name = "Pan Naranja", Price = 55, Category = "Base", PrepTime = 10, Type = "Sólido" },
                new() { Id = Guid.NewGuid().ToString(),  Name = "Pan 3 Leches", Price = 60, Category = "Base", PrepTime = 10, Type = "Sólido" },

                new() { Id = Guid.NewGuid().ToString(),  Name = "Crema Chocolate", Price = 30, Category = "Relleno", PrepTime = 5, Type = "Crema" },
                new() { Id = Guid.NewGuid().ToString(),  Name = "Crema Vainilla", Price = 28, Category = "Relleno", PrepTime = 5, Type = "Crema" },
                new() { Id = Guid.NewGuid().ToString(),  Name = "Mermelada Fresa", Price = 28, Category = "Relleno", PrepTime = 5, Type = "Crema" },
                new() { Id = Guid.NewGuid().ToString(),  Name = "Mermelada Zarzamora", Price = 28, Category = "Relleno", PrepTime = 5, Type = "Crema" },
                new() { Id = Guid.NewGuid().ToString(),  Name = "Mernelada Durazno", Price = 28, Category = "Relleno", PrepTime = 5, Type = "Crema" },
                new() { Id = Guid.NewGuid().ToString(),  Name = "Mermelada Mango", Price = 30, Category = "Relleno", PrepTime = 5, Type = "Crema" },
                new() { Id = Guid.NewGuid().ToString(),  Name = "Mantequilla Mani", Price = 28, Category = "Relleno", PrepTime = 5, Type = "Crema" },
                new() { Id = Guid.NewGuid().ToString(),  Name = "Crema Mazapan", Price = 35, Category = "Relleno", PrepTime = 5, Type = "Crema" },
                new() { Id = Guid.NewGuid().ToString(),  Name = "Crema Pastelera Tradicioal", Price = 25, Category = "Relleno", PrepTime = 5, Type = "Crema" },

                new() { Id = Guid.NewGuid().ToString(),  Name = "Chispas Color", Price = 20, Category = "Decoración", PrepTime = 2, Type = "Sólido" },
                new() { Id = Guid.NewGuid().ToString(),  Name = "Chispas Chocolate", Price = 20, Category = "Decoración", PrepTime = 2, Type = "Sólido" },
                new() { Id = Guid.NewGuid().ToString(),  Name = "Fondant Rosa", Price = 35, Category = "Decoración", PrepTime = 3, Type = "Fondant" },
                new() { Id = Guid.NewGuid().ToString(),  Name = "Fondant Azul", Price = 35, Category = "Decoración", PrepTime = 3, Type = "Fondant" },
                new() { Id = Guid.NewGuid().ToString(),  Name = "Fondant Morado", Price = 35, Category = "Decoración", PrepTime = 3, Type = "Fondant" },
                new() { Id = Guid.NewGuid().ToString(),  Name = "Fondant Blanco", Price = 35, Category = "Decoración", PrepTime = 3, Type = "Fondant" },
                new() { Id = Guid.NewGuid().ToString(),  Name = "Fondant Regro", Price = 35, Category = "Decoración", PrepTime = 3, Type = "Fondant" },
                new() { Id = Guid.NewGuid().ToString(),  Name = "Fondant Violeta", Price = 35, Category = "Decoración", PrepTime = 3, Type = "Fondant" },
                new() { Id = Guid.NewGuid().ToString(),  Name = "Fondant Verde", Price = 35, Category = "Decoración", PrepTime = 3, Type = "Fondant" },
                new() { Id = Guid.NewGuid().ToString(),  Name = "Fondant Turqueza", Price = 35, Category = "Decoración", PrepTime = 3, Type = "Fondant" },
                new() { Id = Guid.NewGuid().ToString(),  Name = "Fondant Rojo", Price = 35, Category = "Decoración", PrepTime = 3, Type = "Fondant" },
                new() { Id = Guid.NewGuid().ToString(),  Name = "Fondant Amarillo", Price = 35, Category = "Decoración", PrepTime = 3, Type = "Fondant" },
                new() { Id = Guid.NewGuid().ToString(),  Name = "Chantilly Vainilla", Price = 25, Category = "Decoración", PrepTime = 2, Type = "Chantilly" },

                new() { Id = Guid.NewGuid().ToString(),  Name = "Fresas", Price = 25, Category = "Topping", PrepTime = 3, Type = "Fruta" },
                new() { Id = Guid.NewGuid().ToString(),  Name = "Nuez", Price = 18, Category = "Topping", PrepTime = 2, Type = "Sólido" }
            };

            await _ingredients.InsertManyAsync(ingredients);
        }
    }
}
