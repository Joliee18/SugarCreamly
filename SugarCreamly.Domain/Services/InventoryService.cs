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
        private readonly INotificationService _notificationService;

        public InventoryService(IInventoryRepository inventoryRepo, INotificationService notificationService)
        {
            _inventoryRepo = inventoryRepo;
            _notificationService = notificationService;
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

            // Si ok, decrementar y alertar si baja del nivel mínimo
            foreach (var req in list)
            {
                var item = await _inventoryRepo.GetByIngredientIdAsync(req.ingredientId);
                if (item == null) return false;
                item.Quantity -= req.quantity;
                item.LastUpdated = System.DateTime.UtcNow;
                await _inventoryRepo.UpdateAsync(item);

                // Validar nivel de stock mínimo
                if (item.Quantity < item.MinimumStock)
                {
                    var subject = $"Alerta de Stock Bajo: {item.IngredientName}";
                    var message = $"El stock del ingrediente '{item.IngredientName}' ({item.IngredientId}) ha bajado a {item.Quantity} {item.Unit}. El nivel mínimo de reorden es {item.MinimumStock} {item.Unit}.";
                    
                    // Disparar alertas de forma asíncrona en segundo plano sin bloquear el hilo principal
                    _ = Task.Run(async () =>
                    {
                        try
                        {
                            await _notificationService.SendAdminAlertAsync(subject, message);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"[ALERT WARNING] Error enviando alerta: {ex.Message}");
                        }
                    });
                }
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