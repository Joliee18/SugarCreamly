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

        public async Task<ConsumeResponse> TryReserveIngredientsAsync(IEnumerable<(string ingredientId, double quantity)> requirements)
        {
            var list = requirements.ToList();
            var response = new ConsumeResponse();
            var failedIngredients = new List<string>();

            // Validar disponibilidad
            foreach (var req in list)
            {
                var item = await _inventoryRepo.GetByIngredientIdAsync(req.ingredientId);
                if (item == null || item.Quantity < req.quantity)
                {
                    failedIngredients.Add(req.ingredientId);
                }
            }

            if (failedIngredients.Count > 0)
            {
                response.Success = false;
                response.FailedItems = failedIngredients;
                response.Message = $"Ingredientes insuficientes: {string.Join(", ", failedIngredients)}";
                return response;
            }

            // Decrementar y alertar si baja del nivel mínimo
            foreach (var req in list)
            {
                var item = await _inventoryRepo.GetByIngredientIdAsync(req.ingredientId);
                if (item == null) continue;

                item.Quantity -= req.quantity;
                item.LastUpdated = System.DateTime.UtcNow;
                await _inventoryRepo.UpdateAsync(item);

                response.ConsumedItems.Add(new ConsumedItem
                {
                    IngredientId = item.IngredientId,
                    IngredientName = item.IngredientName,
                    QuantityConsumed = req.quantity,
                    RemainingStock = item.Quantity,
                    Unit = item.Unit
                });

                if (item.Quantity < item.MinimumStock)
                {
                    var subject = $"Alerta de Stock Bajo: {item.IngredientName}";
                    var message = $"El stock del ingrediente '{item.IngredientName}' ({item.IngredientId}) ha bajado a {item.Quantity} {item.Unit}. El nivel mínimo de reorden es {item.MinimumStock} {item.Unit}.";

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

            response.Success = true;
            response.Message = $"Reserva exitosa de {response.ConsumedItems.Count} ingrediente(s)";
            return response;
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