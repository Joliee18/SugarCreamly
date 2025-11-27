using SugarCreamly.Domain.Entities;
using SugarCreamly.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SugarCreamly.Domain.Services
{
    public class InventoryService:IInventoryService
    {
        private readonly IInventoryRepository _inventoryRepo;

        public InventoryService(IInventoryRepository inventoryRepo)
        {
            _inventoryRepo = inventoryRepo;
        }

        // Intenta reservar ingredientes: atomico a nivel de aplicación (no transaccional aquí)
        public async Task<bool> TryReserveIngredientsAsync(IEnumerable<(string ingredientId, double quantity)> requirements)
        {
            var list = requirements.ToList();

            // Validar disponibilidad
            foreach (var req in list)
            {
                var item = await _inventoryRepo.GetByIngredientIdAsync(req.ingredientId);
                if (item == null || item.Quantity < req.quantity) return false;
            }

            // Si ok, decrementar
            foreach (var req in list)
            {
                var item = await _inventoryRepo.GetByIngredientIdAsync(req.ingredientId);
                if (item == null) return false;
                item.Quantity -= req.quantity;
                item.LastUpdated = System.DateTime.UtcNow;
                await _inventoryRepo.UpdateAsync(item);
            }

            return true;
        }

        public async Task ReplenishAsync(string ingredientId, double quantity)
        {
            var item = await _inventoryRepo.GetByIngredientIdAsync(ingredientId);
            if (item == null)
            {
                await _inventoryRepo.CreateAsync(new InventoryItem
                {
                    IngredientId = ingredientId,
                    Quantity = quantity,
                    MinimumStock = 0,
                    Unit = "unidad"
                });
            }
            else
            {
                item.Quantity += quantity;
                item.LastUpdated = System.DateTime.UtcNow;
                await _inventoryRepo.UpdateAsync(item);
            }
        }
    }
}
