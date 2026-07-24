using SugarCreamly.Domain.Entities;
using SugarCreamly.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SugarCreamly.Domain.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orders;
        private readonly IInventoryService _inventory;
        private readonly IProductService _productService;

        public OrderService(IOrderRepository orders, IInventoryService inventory, IProductService productService)
        {
            _orders = orders;
            _inventory = inventory;
            _productService = productService;
        }

        // Crea la orden: reserva inventario y persiste
        public async Task<Order> CreateOrderAsync(
            string customerId,
            List<OrderItem> items,
            string paymentMethod,
            string notes)
        {
            int totalPrepMinutes = 0;
            if (_productService != null)
            {
                foreach (var item in items)
                {
                    try
                    {
                        var product = await _productService.GetProductByIdAsync(item.ProductId);
                        if (product != null)
                        {
                            totalPrepMinutes += product.PreparationTime * item.Quantity;
                        }
                    }
                    catch
                    {
                        // Fallback si falla la llamada remota HTTP
                    }
                }
            }

            var order = new Order
            {
                CustomerId = customerId,
                Item = items,
                TotalPrice = CalculateTotal(items),
                Status = "Recibido",
                CreatedAt = DateTime.UtcNow,
                PrepTime = totalPrepMinutes > 0 ? totalPrepMinutes : 120,
                EstimatedReadyAt = DateTime.UtcNow.AddMinutes(totalPrepMinutes > 0 ? totalPrepMinutes : 120),
            };

            await _orders.CreateAsync(order);
            return order;
        }

        private decimal CalculateTotal(List<OrderItem> items)
        {
            decimal total = 0m;

            foreach (var it in items)
            {
                total += it.Total; // UnitPrice * Quantity
            }

            return total;
        }

        public async Task<List<Order>> GetAllOrdersAsync() =>
            await _orders.GetAllAsync();

        public async Task<Order?> GetByIdAsync(string id) => await _orders.GetByIdAsync(id);

        public async Task UpdateStatusAsync(string orderId, string newStatus)
        {
            var order = await _orders.GetByIdAsync(orderId);
            if (order == null) throw new System.InvalidOperationException("Orden no encontrada.");

            if (!OrderStatus.IsValid(newStatus))
                throw new System.InvalidOperationException($"Estado '{newStatus}' no es válido.");

            if (!OrderStatus.CanTransition(order.Status, newStatus))
            {
                var allowed = string.Join(", ", OrderStatus.GetAllowedTransitions(order.Status));
                throw new System.InvalidOperationException(
                    $"No se puede transicionar de '{order.Status}' a '{newStatus}'. Transiciones permitidas: {allowed}");
            }

            // Reservar inventario al pasar a EnPreparacion
            if (newStatus == OrderStatus.EnPreparacion)
            {
                var requirements = new List<(string ingredientId, double quantity)>();

                foreach (var item in order.Item)
                {
                    var product = await _productService.GetProductByIdAsync(item.ProductId);
                    if (product != null && product.Ingredients != null)
                    {
                        foreach (var ing in product.Ingredients)
                        {
                            requirements.Add((ing.Id, 1.0 * item.Quantity));
                        }
                    }
                }

                if (requirements.Count > 0)
                {
                    var consumeResult = await _inventory.TryReserveIngredientsAsync(requirements);
                    if (!consumeResult.Success)
                    {
                        throw new System.InvalidOperationException($"Stock insuficiente en el inventario: {consumeResult.Message}");
                    }
                }
            }

            order.Status = newStatus;
            await _orders.UpdateAsync(order);
        }

        public async Task<Order?> GetOrderByIdAsync(string id)
        {
            return await _orders.GetByIdAsync(id);
        }

        public async Task<Ticket?> GetTicketByIdAsync(string id)
        {
            if (string.IsNullOrEmpty(id))
                return null;

            var order = await _orders.GetByIdAsync(id);
            if (order == null) return null;

            var subtotal = order.TotalPrice;
            var tax = Math.Round(subtotal * 0.16m, 2);
            var total = subtotal + tax;

            var ticket = new Ticket
            {
                Id = Guid.NewGuid().ToString(),
                OrderId = order.Id,
                Subtotal = subtotal,
                Tax = tax,
                Total = total,
                IssueDate = DateTime.UtcNow
            };

            return ticket;
        }

        public async Task UpdateAsync(Order order)
        {
            order.EstimatedReadyAt = order.CreatedAt.AddMinutes(order.PrepTime > 0 ? order.PrepTime : 120);
            await _orders.UpdateAsync(order);
        }

    }
}
