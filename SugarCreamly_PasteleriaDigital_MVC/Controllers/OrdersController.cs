using Microsoft.AspNetCore.Mvc;
using SugarCreamly.Domain.Entities;
using SugarCreamly.Domain.Interfaces;
using SugarCreamly_PasteleriaDigital_MVC.Models;

namespace SugarCreamly_PasteleriaDigital_MVC.Controllers
{
    public class OrdersController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly IProductService _productService;

        public OrdersController(IOrderService orderService, IProductService productService)
        {
            _orderService = orderService;
            _productService = productService;
        }

        public async Task<IActionResult> Index()
        {
            var orders = await _orderService.GetAllOrdersAsync();

            var vm = orders.Select(o => new OrderViewModel
            {
                Id = o.Id,
                CustomerName = o.CustomerName,
                Status = o.Status,
                TotalPrice = o.TotalPrice
            });

            return View(vm);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Products = await _productService.GetAllProductsAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(OrderViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Products = await _productService.GetAllProductsAsync();
                return View(model);
            }

            // 1. Obtener los productos por ID
            var products = await _productService.GetProductsByIdsAsync(model.ProductIds);

            // 2. Convertir productos a OrderItem
            var items = products.Select(p => new OrderItem
            {
                ProductId = p.Id,
                Name = p.Name,
                Quantity = 1,          // puedes ajustarlo 
                UnitPrice = p.BasePrice
            }).ToList();

            // 3. Crear la orden correctamente según IOrderService
            await _orderService.CreateOrderAsync(
                model.CustomerId,      // debe existir en el viewmodel
                items,                 // ← ahora SÍ es List<OrderItem>
                model.PaymentMethod,   // debe existir en tu viewmodel
                model.Notes            // también debe existir
            );

            return RedirectToAction("Index");
        }


        [HttpGet]
        public async Task<IActionResult> OrderSummary(string id)
        {
            if (id == null)
                return BadRequest("El id es requerido.");

            var order = await _orderService.GetOrderByIdAsync(id);

            if (order == null)
                return NotFound();

            return View(order);
            
        }
        [HttpPost]
        public IActionResult OrderSummary(List<string> selectedIngredients)
        {
            return View();
        }



    }
}
