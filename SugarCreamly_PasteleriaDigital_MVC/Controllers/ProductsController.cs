using Microsoft.AspNetCore.Mvc;
using SugarCreamly.Domain.Entities;
using SugarCreamly.Domain.Interfaces;
using SugarCreamly.Domain.Services;
using SugarCreamly_PasteleriaDigital_MVC.Models;
using System.Security.Claims;
using System.Xml.Linq;

namespace SugarCreamly_PasteleriaDigital_MVC.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IProductService _productService;
        private readonly IRecommendationService _recommendationService;
        private readonly IOrderService _orderService;
        private readonly ILogger<ProductsController> _logger;


        public ProductsController(IProductService productService, IRecommendationService recommendationService, IOrderService orderService, ILogger<ProductsController> logger)
        {
            _productService = productService;
            _recommendationService = recommendationService;
            _orderService = orderService;
            _logger = logger;
        }

        public async Task<IActionResult> Index(string name)
        {
            // Obtener todos los productos del servicio
            var products = await _productService.GetAllProductsAsync();

            var viewModel = products.Select(p => new ProductViewModel
            {
                Id = p.Id,
                Name = p.Name,
                BasePrice = p.BasePrice,
                Description = p.Description
            }).ToList();

            
            return View(viewModel);
        }
        public IActionResult Pasteles()
        {
            var productos = new List<ProductViewModel>
    {
        new(){ Id="P01", Name="Pastel Chocolate", BasePrice=120, Description="Delicioso pastel de chocolate."},
        new(){ Id="P02", Name="Pastel Vainilla", BasePrice=100, Description="Pastel clásico de vainilla."}
    };
            return View("Pasteles", productos);
        }

        public IActionResult Cupcakes()
        {
            var productos = new List<ProductViewModel>
    {
        new(){ Id="C01", Name="Cupcake Chocolate", BasePrice=25, Description="Mini pastel de chocolate."},
        new(){ Id="C02", Name="Cupcake Vainilla", BasePrice=20, Description="Cupcake clásico de vainilla."}
    };
            return View("Cupcakes", productos);
        }

        public IActionResult Galletas()
        {
            var productos = new List<ProductViewModel>
    {
        new(){ Id="G01", Name="Galleta Choco Chips", BasePrice=15, Description="Galleta con chispas de chocolate."},
        new(){ Id="G02", Name="Galleta Avena", BasePrice=18, Description="Galleta de avena y frutos secos."}
    };
            return View("Galletas", productos);
        }

        public IActionResult Postres()
        {
            var productos = new List<ProductViewModel>
    {
        new(){ Id="D01", Name="Cheesecake", BasePrice=45, Description="Delicioso cheesecake con frutos rojos."},
        new(){ Id="D02", Name="Brownie", BasePrice=30, Description="Brownie clásico de chocolate."}
    };
            return View("Postres", productos);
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

        public async Task<IActionResult> Customize(string? id)
        {
            Product? product;
            if (string.IsNullOrEmpty(id))
            {
                // Si no hay ID, tomamos el primero (útil para el botón "Crear Pastel" del Home)
                var allProducts = await _productService.GetAllProductsAsync();
                product = allProducts.FirstOrDefault();
            }
            else
            {
                product = await _productService.GetProductByIdAsync(id);
            }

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
                PreparationTime = product.PreparationTime
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Customize(CustomizeProductViewModel model)
        {
            _logger.LogInformation("POST Customize invoked. Product.Id={ProductId}", model?.Product?.Id);

            if (model == null)
            {
                _logger.LogWarning("Customize model null");
                return RedirectToAction("Index");
            }

            if (string.IsNullOrEmpty(model.Product?.Id))
            {
                _logger.LogWarning("Product.Id missing in Customize POST");
                TempData["Error"] = "El producto es inválido.";
                return RedirectToAction("Index");
            }

            model.SelectedIngredientIds ??= new List<string>();

            // obtener ingredientes reales para calcular precio final
            var allIngredients = await _productService.GetAllIngredientsAsync();
            var selectedIngredients = allIngredients.Where(i => model.SelectedIngredientIds.Contains(i.Id)).ToList();
            decimal finalPrice = model.Product.BasePrice + selectedIngredients.Sum(i => i.Price);

            // Calcular el tiempo de preparación sumando el del producto base y el de los ingredientes seleccionados
            var baseProduct = await _productService.GetProductByIdAsync(model.Product.Id);
            int totalPrepTime = (baseProduct?.PreparationTime ?? 30) + selectedIngredients.Sum(i => i.PrepTime);

            // 1. Persistir el producto personalizado en la base de datos a través del servicio de catálogo
            string customizedProductId = await _productService.CreateCustomizedProductAsync(model.Product.Id, model.SelectedIngredientIds);

            // 2. Crear la orden referenciando el producto personalizado creado
            var order = await _orderService.CreateOrderAsync(
                customerId: "TEMP",
                items: new List<OrderItem>
                {
                    new OrderItem
                    {
                        ProductId = customizedProductId,
                        Name = $"{model.Product.Name} Personalizado",
                        Quantity = 1,
                        UnitPrice = finalPrice
                    }
                },
                paymentMethod: "Pendiente",
                notes: ""
            );

            // Asignar el tiempo de preparación calculado a la orden y guardar
            order.PrepTime = totalPrepTime;
            await _orderService.UpdateAsync(order);

            _logger.LogInformation("Order created with Id={OrderId} and PrepTime={PrepTime}", order.Id, order.PrepTime);

            return RedirectToAction("Ticket", "Orders", new { id = order.Id });
        }

    }
}
