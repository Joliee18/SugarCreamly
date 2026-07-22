using Microsoft.EntityFrameworkCore;
using SugarCreamly.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SugarCreamly.Infrastructure.Data
{
    public class DatabaseSeeder
    {
        private readonly SugarCreamlyDbContext _context;

        public DatabaseSeeder(SugarCreamlyDbContext context)
        {
            _context = context;
        }

        public async Task SeedAsync()
        {
            // Aplica automáticamente cualquier migración pendiente, creando la base de datos y tablas si no existen
            await _context.Database.MigrateAsync();

            await SeedIngredients();
            await SeedProducts();
            await SeedInventory();
        }

        private async Task SeedProducts()
        {
            // Buscar ingredientes para asociarlos a los productos estándar
            var panVainilla = await _context.Ingredients.FirstOrDefaultAsync(i => i.Id == "ing-pan-vainilla");
            var panRedVelvet = await _context.Ingredients.FirstOrDefaultAsync(i => i.Id == "ing-pan-redvelvet");
            var cremaVainilla = await _context.Ingredients.FirstOrDefaultAsync(i => i.Id == "ing-crema-vainilla");
            var mermeladaFresa = await _context.Ingredients.FirstOrDefaultAsync(i => i.Id == "ing-mermelada-fresa");
            var chispasChocolate = await _context.Ingredients.FirstOrDefaultAsync(i => i.Id == "ing-chispas-chocolate");
            var fresas = await _context.Ingredients.FirstOrDefaultAsync(i => i.Id == "ing-fresas");

            var productsToSeed = new List<Product>
            {
                new() 
                { 
                    Id = "pastel-base-personalizable", 
                    Name = "Pastel Base Personalizable", 
                    Description = "Pastel básico para personalizar con ingredientes a tu gusto", 
                    BasePrice = 150, 
                    IsCustomizable = true, 
                    PreparationTime = 30 
                },
                new() 
                { 
                    Id = "cupcake-vainilla-pack", 
                    Name = "Pack Cupcakes de Vainilla (6 uds)", 
                    Description = "Deliciosos cupcakes de vainilla esponjosos con betún de mantequilla", 
                    BasePrice = 120, 
                    IsCustomizable = false, 
                    PreparationTime = 15,
                    Ingredients = new List<Ingredient> { panVainilla, cremaVainilla }.Where(x => x != null).ToList()
                },
                new() 
                { 
                    Id = "cheesecake-frutos-rojos", 
                    Name = "Cheesecake de Frutos Rojos", 
                    Description = "Tarta cremosa de queso fría decorada con mermelada y frutos rojos", 
                    BasePrice = 220, 
                    IsCustomizable = false, 
                    PreparationTime = 20,
                    Ingredients = new List<Ingredient> { cremaVainilla, mermeladaFresa, fresas }.Where(x => x != null).ToList()
                },
                new() 
                { 
                    Id = "galletas-chispas-pack", 
                    Name = "Galletas con Chispas de Chocolate (12 uds)", 
                    Description = "Crujientes galletas caseras horneadas con chispas de chocolate belga", 
                    BasePrice = 90, 
                    IsCustomizable = false, 
                    PreparationTime = 10,
                    Ingredients = new List<Ingredient> { panVainilla, chispasChocolate }.Where(x => x != null).ToList()
                },
                new() 
                { 
                    Id = "pastel-red-velvet-completo", 
                    Name = "Pastel Red Velvet Familiar", 
                    Description = "Clásico pastel de terciopelo rojo relleno y cubierto de betún de queso crema", 
                    BasePrice = 320, 
                    IsCustomizable = false, 
                    PreparationTime = 40,
                    Ingredients = new List<Ingredient> { panRedVelvet, cremaVainilla }.Where(x => x != null).ToList()
                }
            };

            foreach (var p in productsToSeed)
            {
                if (!await _context.Products.AnyAsync(x => x.Id == p.Id || x.Name == p.Name))
                {
                    await _context.Products.AddAsync(p);
                }
            }
            await _context.SaveChangesAsync();
        }

        private async Task SeedIngredients()
        {
            var ingredients = new List<Ingredient>()
            {
                new() { Id = "ing-pan-vainilla", Name = "Pan Vainilla", Price = 50, Category = "Base", PrepTime = 10, Type = "Sólido" },
                new() { Id = "ing-pan-chocolate",  Name = "Pan Chocolate", Price = 55, Category = "Base", PrepTime = 10, Type = "Sólido" },
                new() { Id = "ing-pan-redvelvet",  Name = "Pan RedVelvet", Price = 57, Category = "Base", PrepTime = 10, Type = "Sólido" },
                new() { Id = "ing-pan-naranja",  Name = "Pan Naranja", Price = 55, Category = "Base", PrepTime = 10, Type = "Sólido" },
                new() { Id = "ing-pan-3leches",  Name = "Pan 3 Leches", Price = 60, Category = "Base", PrepTime = 10, Type = "Sólido" },

                new() { Id = "ing-crema-chocolate",  Name = "Crema Chocolate", Price = 30, Category = "Relleno", PrepTime = 5, Type = "Crema" },
                new() { Id = "ing-crema-vainilla",  Name = "Crema Vainilla", Price = 28, Category = "Relleno", PrepTime = 5, Type = "Crema" },
                new() { Id = "ing-mermelada-fresa",  Name = "Mermelada Fresa", Price = 28, Category = "Relleno", PrepTime = 5, Type = "Crema" },
                new() { Id = "ing-mermelada-zarzamora",  Name = "Mermelada Zarzamora", Price = 28, Category = "Relleno", PrepTime = 5, Type = "Crema" },
                new() { Id = "ing-mermelada-durazno",  Name = "Mernelada Durazno", Price = 28, Category = "Relleno", PrepTime = 5, Type = "Crema" },
                new() { Id = "ing-mermelada-mango",  Name = "Mermelada Mango", Price = 30, Category = "Relleno", PrepTime = 5, Type = "Crema" },
                new() { Id = "ing-mantequilla-mani",  Name = "Mantequilla Mani", Price = 28, Category = "Relleno", PrepTime = 5, Type = "Crema" },
                new() { Id = "ing-crema-mazapan",  Name = "Crema Mazapan", Price = 35, Category = "Relleno", PrepTime = 5, Type = "Crema" },
                new() { Id = "ing-crema-pastelera",  Name = "Crema Pastelera Tradicional", Price = 25, Category = "Relleno", PrepTime = 5, Type = "Crema" },

                new() { Id = "ing-chispas-color",  Name = "Chispas Color", Price = 20, Category = "Decoración", PrepTime = 2, Type = "Sólido" },
                new() { Id = "ing-chispas-chocolate",  Name = "Chispas Chocolate", Price = 20, Category = "Decoración", PrepTime = 2, Type = "Sólido" },
                new() { Id = "ing-fondant-rosa",  Name = "Fondant Rosa", Price = 35, Category = "Decoración", PrepTime = 3, Type = "Fondant" },
                new() { Id = "ing-fondant-azul",  Name = "Fondant Azul", Price = 35, Category = "Decoración", PrepTime = 3, Type = "Fondant" },
                new() { Id = "ing-fondant-morado",  Name = "Fondant Morado", Price = 35, Category = "Decoración", PrepTime = 3, Type = "Fondant" },
                new() { Id = "ing-fondant-blanco",  Name = "Fondant Blanco", Price = 35, Category = "Decoración", PrepTime = 3, Type = "Fondant" },
                new() { Id = "ing-fondant-negro",  Name = "Fondant Negro", Price = 35, Category = "Decoración", PrepTime = 3, Type = "Fondant" },
                new() { Id = "ing-chantilly-vainilla",  Name = "Chantilly Vainilla", Price = 25, Category = "Decoración", PrepTime = 2, Type = "Chantilly" },

                new() { Id = "ing-fresas",  Name = "Fresas", Price = 25, Category = "Topping", PrepTime = 3, Type = "Fruta" },
                new() { Id = "ing-nuez",  Name = "Nuez", Price = 18, Category = "Topping", PrepTime = 2, Type = "Sólido" }
            };

            foreach (var ing in ingredients)
            {
                if (!await _context.Ingredients.AnyAsync(x => x.Id == ing.Id || x.Name == ing.Name))
                {
                    await _context.Ingredients.AddAsync(ing);
                }
            }
            await _context.SaveChangesAsync();
        }

        private async Task SeedInventory()
        {
            var inventoryToSeed = new List<InventoryItem>
            {
                new() { Id = "inv-pan-vainilla", IngredientId = "ing-pan-vainilla", IngredientName = "Pan Vainilla", Quantity = 50.0, MinimumStock = 10.0, Unit = "Uds" },
                new() { Id = "inv-pan-chocolate", IngredientId = "ing-pan-chocolate", IngredientName = "Pan Chocolate", Quantity = 45.0, MinimumStock = 10.0, Unit = "Uds" },
                new() { Id = "inv-pan-redvelvet", IngredientId = "ing-pan-redvelvet", IngredientName = "Pan Red Velvet", Quantity = 30.0, MinimumStock = 5.0, Unit = "Uds" },
                new() { Id = "inv-crema-chocolate", IngredientId = "ing-crema-chocolate", IngredientName = "Crema Chocolate", Quantity = 15.5, MinimumStock = 3.0, Unit = "Kg" },
                new() { Id = "inv-crema-vainilla", IngredientId = "ing-crema-vainilla", IngredientName = "Crema Vainilla", Quantity = 20.0, MinimumStock = 3.0, Unit = "Kg" },
                new() { Id = "inv-mermelada-fresa", IngredientId = "ing-mermelada-fresa", IngredientName = "Mermelada Fresa", Quantity = 12.0, MinimumStock = 2.0, Unit = "Kg" },
                new() { Id = "inv-fresas", IngredientId = "ing-fresas", IngredientName = "Fresas Frescas", Quantity = 8.5, MinimumStock = 2.0, Unit = "Kg" },
                new() { Id = "inv-nuez", IngredientId = "ing-nuez", IngredientName = "Nuez Picada", Quantity = 5.0, MinimumStock = 1.0, Unit = "Kg" }
            };

            foreach (var item in inventoryToSeed)
            {
                if (!await _context.InventoryItems.AnyAsync(x => x.Id == item.Id || x.IngredientId == item.IngredientId))
                {
                    await _context.InventoryItems.AddAsync(item);
                }
            }
            await _context.SaveChangesAsync();
        }
    }
}
