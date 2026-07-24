using Microsoft.EntityFrameworkCore;
using SugarCreamly.Domain.Entities;

namespace SugarCreamly.Infrastructure.Data
{
    public class InventoryDatabaseSeeder
    {
        private readonly InventoryDbContext _context;

        public InventoryDatabaseSeeder(InventoryDbContext context)
        {
            _context = context;
        }

        public async Task SeedAsync()
        {
            await _context.Database.EnsureCreatedAsync();

            await SeedInventory();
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
