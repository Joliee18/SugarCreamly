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
    }
}
