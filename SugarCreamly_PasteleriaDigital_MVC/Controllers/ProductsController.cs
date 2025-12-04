using Microsoft.AspNetCore.Mvc;
using SugarCreamly.Domain.Interfaces;
using SugarCreamly_PasteleriaDigital_MVC.Models;
using System.Security.Claims;

namespace SugarCreamly_PasteleriaDigital_MVC.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IProductService _productService;
        private readonly IRecommendationService _recommendationService;

        public ProductsController(IProductService productService, IRecommendationService recommendationService)
        {
            _productService = productService;
            _recommendationService = recommendationService;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _productService.GetAllProductsAsync();

            var viewModel = products.Select(p => new ProductViewModel
            {
                Id = p.Id,
                Name = p.Name,
                BasePrice = p.BasePrice,
                Description = p.Description
            });

            return View(viewModel);
        }

        public async Task<IActionResult> Details(string id)
        {
            var product = await _productService.GetProductByIdAsync(id);

            if (product == null)
                return NotFound();

            var vm = new ProductViewModel
            {
                Id = product.Id,
                Name = product.Name,
                BasePrice = product.BasePrice,
                Description = product.Description
            };

            return View(vm);
        }

        public async Task<IActionResult> Recommendations()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var recommendations = await _recommendationService.GetRecommendedProductsAsync(userId);


            var vm = recommendations.Select(p => new RecommendationViewModel
            {
                ProductId = p.Id,
                ProductName = p.Name,
                EstimatedPrice = p.BasePrice
            });

            return View(vm);
        }

        public async Task<IActionResult> Customize(string id)
        {
            var product = await _productService.GetProductByIdAsync(id);

            if (product == null)
                return NotFound();

            var ingredients = await _productService.GetAllIngredientsAsync();

            var ingredientViewModels = ingredients.Select(i => new IngredientViewModel
            {
                Id = i.Id,       // ahora es string → string ✔
                Name = i.Name,
                Price = i.Price,
                Category = i.Category,
                PrepTime = i.PrepTime,
                Type = i.Type
            }).ToList();

            var vm = new CustomizeProductViewModel
            {
                Product = new ProductViewModel
                {
                    Id = product.Id,
                    Name = product.Name,
                    Description = product.Description,
                    BasePrice = product.BasePrice
                },

                Bases = ingredientViewModels.Where(i => i.Category == "Base").ToList(),
                Fillings = ingredientViewModels.Where(i => i.Category == "Relleno").ToList(),
                Decorations = ingredientViewModels.Where(i => i.Category == "Decoración").ToList(),
                Toppings = ingredientViewModels.Where(i => i.Category == "Topping").ToList(),

                SelectedIngredientIds = new List<string>(),
                TotalPrice = product.BasePrice,
                PreparationTime = 30
            };

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Customize(CustomizeProductViewModel model)
        {
            // En lugar de validar TODO el modelo
            if (string.IsNullOrEmpty(model.Product?.Id))
            {
                TempData["Error"] = "El producto es inválido.";
                return RedirectToAction("Index");
            }

            // SelectedIngredientIds puede venir null si no eligió ninguno
            model.SelectedIngredientIds ??= new List<string>();

            var ticketId = await _productService.CreateCustomizedProductAsync(
                model.Product.Id,
                model.SelectedIngredientIds
            );

            if (string.IsNullOrEmpty(ticketId))
            {
                TempData["Error"] = "No se pudo crear el ticket.";
                return View(model);
            }

            return RedirectToAction("OrderSummary", "Orders", new { id = ticketId });
        }


    }
}
