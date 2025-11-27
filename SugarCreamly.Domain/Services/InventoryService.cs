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

            public async Task<List<InventoryItem>> GetAllInventoryAsync()
             => await _inventoryRepo.GetAllAsync();

            public async Task<InventoryItem?> GetInventoryItemByIdAsync(string id)
                => await _inventoryRepo.GetByIdAsync(id);

        public async Task UpdateInventoryItemAsync(string id, double quantity, double minimumStock)
        {
            var item = await _inventoryRepo.GetByIdAsync(id);
            if (item == null) return;

            item.Quantity = quantity;
            item.MinimumStock = minimumStock;
            item.LastUpdated = DateTime.UtcNow;

            await _inventoryRepo.UpdateAsync(item);
        }


        public async Task AddInventoryItemAsync(InventoryItem item)
                => await _inventoryRepo.CreateAsync(item);

            public async Task DeleteInventoryItemAsync(string id)
                => await _inventoryRepo.DeleteAsync(id);
    }
}