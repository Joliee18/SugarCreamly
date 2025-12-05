using SendGrid.Helpers.Mail;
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
        //private readonly INotificationService _notification;

        public OrderService(IOrderRepository orders, IInventoryService inventory )//, INotificationService notification)
        {
            _orders = orders;
            _inventory = inventory;
            //_notification = notification;
        }

        // Crea la orden: reserva inventario y persiste
        public async Task<Order> CreateOrderAsync(
            string customerId,
            List<OrderItem> items,
            string paymentMethod,
            string notes)
        {
            var order = new Order
            {
                CustomerId = customerId,
                Item = items,
                TotalPrice = CalculateTotal(items),
                Status = "Recibido",
                CreatedAt = DateTime.UtcNow,
                EstimatedReadyAt = DateTime.UtcNow.AddHours(2),
                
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

            order.Status = newStatus;
            await _orders.UpdateAsync(order);

            //await _notification.NotifyOrderStatusChangeAsync(order, newStatus);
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

            // Si solo tiene 1 item, ese es el producto del ticket
            string productName = order.Item.Count == 1
                ? order.Item[0].Name
                : "Pedido Personalizado";

            // Lista de items (cada uno es un producto dentro de la orden)
            var itemNames = order.Item
                .Select(i => $"{i.Name} x{i.Quantity}")
                .ToList();

            var ticket = new Ticket
            {
                Id = order.Id,
                ProductName = productName,
                TotalPrice = order.TotalPrice,
                PreparationTime = order.PrepTime,
                Items = itemNames
            };

            return ticket;
        }

        public async Task UpdateAsync(Order order)
        {
            await _orders.UpdateAsync(order);
        }

    }
}
