using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SugarCreamly.Domain.Interfaces;
using SugarCreamly_PasteleriaDigital_MVC.Models;

namespace SugarCreamly_PasteleriaDigital_MVC.Controllers
{
    [Authorize(Roles = "Trabajador")]
    public class InventoryController : Controller
    {
        private readonly IInventoryService _inventoryService;

        public InventoryController(IInventoryService inventoryService)
        {
            _inventoryService = inventoryService;
        }

        public async Task<IActionResult> Index()
        {
            var items = await _inventoryService.GetAllInventoryAsync();

            var vm = items.Select(i => new InventoryViewModel
            {
                Id = i.Id,
                IngredientName = i.IngredientName,
                Quantity = i.Quantity,
                MinimumStock = i.MinimumStock,
                Unit = i.Unit
            });

            return View(vm);
        }

        public async Task<IActionResult> Edit(string id)
        {
            var item = await _inventoryService.GetInventoryItemByIdAsync(id);
            if (item == null) return NotFound();

            var vm = new InventoryViewModel
            {
                Id = item.Id,
                IngredientName = item.IngredientName,
                Quantity = item.Quantity,
                MinimumStock = item.MinimumStock,
                Unit = item.Unit
            };

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(InventoryViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            await _inventoryService.UpdateInventoryItemAsync(model.Id, model.Quantity, model.MinimumStock);

            return RedirectToAction("Index");
        }
    }
}
