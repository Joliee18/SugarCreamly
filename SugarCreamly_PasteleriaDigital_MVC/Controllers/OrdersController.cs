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

        public async Task<IActionResult> Ticket(string id)
        {
            var ticket = await _orderService.GetTicketByIdAsync(id);

            if (ticket == null)
                return NotFound();

            var model = new TicketViewModel
            {
                TicketId = ticket.Id,
                ProductName = ticket.ProductName,
                TotalPrice = ticket.TotalPrice,
                PreparationTime = ticket.PreparationTime,
                Ingredients = ticket.Items
            };

            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> Ticket(TicketViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Traemos la orden
            var order = await _orderService.GetOrderByIdAsync(model.TicketId);
            if (order == null) return NotFound();

            // Guardamos los datos del comprador
            order.CustomerName = model.BuyerName;
            order.CustomerEmail = model.BuyerEmail;
            order.CustomerPhone = model.BuyerPhone;
            order.CustomerId = model.TicketId;
            order.PrepTime = model.PreparationTime;

            await _orderService.UpdateAsync(order); // DEBE EXISTIR EN IOrderService & Repo

            return RedirectToAction("OrderCompleted", new { id = model.TicketId });
        }

        public async Task<IActionResult> OrderCompleted(string id)
        {
            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null) return NotFound();

            var vm = new OrderViewModel
            {
                Id = order.Id,
                CustomerName = order.CustomerName,
                TotalPrice = order.TotalPrice,
                Status = order.Status
            };

            return View(vm);
        }


    }
}
