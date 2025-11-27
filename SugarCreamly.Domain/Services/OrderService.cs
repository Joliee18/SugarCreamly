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
        private readonly INotificationService _notification;

        public OrderService(IOrderRepository orders, IInventoryService inventory, INotificationService notification)
        {
            _orders = orders;
            _inventory = inventory;
            _notification = notification;
        }

        // Crea la orden: reserva inventario y persiste
        public async Task<Order> CreateOrderAsync(Order order)
        {
            // Construir requirements agregando ingredientes de cada Cake
            var requirements = order.Items
                .SelectMany(cake => cake.ComponentIds) // aquí asumimos que ComponentIds son recipeIds o ingredientIds
                .GroupBy(x => x)
                .Select(g => (ingredientId: g.Key, quantity: 1.0 * g.Count())) // simplificado, adaptar según mapping
                .ToList();

            var ok = await _inventory.TryReserveIngredientsAsync(requirements);
            if (!ok) throw new System.InvalidOperationException("Ingredientes insuficientes para procesar la orden.");

            await _orders.CreateAsync(order);

            // Notificar cliente
            await _notification.NotifyOrderStatusChangeAsync(order, order.Status);

            return order;
        }

        public async Task<Order?> GetByIdAsync(string id) => await _orders.GetByIdAsync(id);

        public async Task UpdateStatusAsync(string orderId, string newStatus)
        {
            var order = await _orders.GetByIdAsync(orderId);
            if (order == null) throw new System.InvalidOperationException("Orden no encontrada.");

            order.Status = newStatus;
            await _orders.UpdateAsync(order);

            await _notification.NotifyOrderStatusChangeAsync(order, newStatus);
        }
    }
}
