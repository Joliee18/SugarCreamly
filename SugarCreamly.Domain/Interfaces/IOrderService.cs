using SugarCreamly.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SugarCreamly.Domain.Interfaces
{
    public interface IOrderService
    {
        Task<Order> CreateOrderAsync(string customerId, List<OrderItem> items, string paymentMethod, string notes);
        Task<List<Order>> GetAllOrdersAsync();
        Task<Order?> GetByIdAsync(string id);
        Task<Order?> GetOrderByIdAsync(string id);
        Task<Ticket?> GetTicketByIdAsync(string id);
        Task UpdateAsync(Order order);
        Task UpdateStatusAsync(string orderId, string newStatus);
    }
}
