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
        private readonly INotificationService _notificationService;

        public OrdersController(IOrderService orderService, IProductService productService, INotificationService notificationService)
        {
            _orderService = orderService;
            _productService = productService;
            _notificationService = notificationService;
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

            // Enviar ticket digital al cliente por correo electrónico
            var ticket = await _orderService.GetTicketByIdAsync(model.TicketId);
            if (ticket != null && !string.IsNullOrEmpty(order.CustomerEmail))
            {
                var emailSubject = $"Tu Ticket de Compra - SugarCreamly #{ticket.Id.Substring(0, 8).ToUpper()}";
                var emailBody = $@"
                    <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px; border: 1px solid #eee; border-radius: 10px;'>
                        <h2 style='color: #d946ef;'>¡Gracias por tu compra, {order.CustomerName}!</h2>
                        <p>Hemos recibido tu pedido y pronto iniciaremos la preparación.</p>
                        <hr style='border: none; border-top: 1px solid #eee;'/>
                        <h3 style='color: #475569;'>Resumen de tu Pedido:</h3>
                        <table style='width: 100%; border-collapse: collapse;'>
                            <tr>
                                <td style='padding: 8px 0; color: #64748b;'><strong>Producto:</strong></td>
                                <td style='padding: 8px 0; text-align: right;'>{ticket.ProductName}</td>
                            </tr>
                            <tr>
                                <td style='padding: 8px 0; color: #64748b;'><strong>Ingredientes:</strong></td>
                                <td style='padding: 8px 0; text-align: right;'>{string.Join(", ", ticket.Items)}</td>
                            </tr>
                            <tr>
                                <td style='padding: 8px 0; color: #64748b;'><strong>Tiempo de Preparación:</strong></td>
                                <td style='padding: 8px 0; text-align: right;'>{ticket.PreparationTime} minutos</td>
                            </tr>
                            <tr style='border-top: 2px solid #eee; font-size: 1.1em; font-weight: bold;'>
                                <td style='padding: 12px 0; color: #d946ef;'>Total Pagado:</td>
                                <td style='padding: 12px 0; text-align: right; color: #d946ef;'>${ticket.TotalPrice:N2} MXN</td>
                            </tr>
                        </table>
                        <hr style='border: none; border-top: 1px solid #eee;'/>
                        <p style='font-size: 0.9em; color: #94a3b8; text-align: center;'>Recibirás notificaciones por correo o SMS conforme avance el estado de tu pedido.</p>
                    </div>
                ";

                try
                {
                    await _notificationService.SendEmailAsync(order.CustomerEmail, emailSubject, emailBody);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[EMAIL TICKET ERROR] No se pudo enviar el ticket por correo al cliente: {ex.Message}");
                }
            }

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
