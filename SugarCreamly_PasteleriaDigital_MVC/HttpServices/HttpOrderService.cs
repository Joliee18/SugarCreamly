using SugarCreamly.Domain.Entities;
using SugarCreamly.Domain.Interfaces;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace SugarCreamly_PasteleriaDigital_MVC.HttpServices
{
    public class HttpOrderService : IOrderService
    {
        private readonly HttpClient _httpClient;

        public HttpOrderService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<Order> CreateOrderAsync(string customerId, List<OrderItem> items, string paymentMethod, string notes)
        {
            var response = await _httpClient.PostAsJsonAsync("api/ordersapi", new
            {
                CustomerId = customerId,
                Items = items,
                PaymentMethod = paymentMethod,
                Notes = notes
            });
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<Order>() ?? new Order();
        }

        public async Task<List<Order>> GetAllOrdersAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<Order>>("api/ordersapi") ?? new List<Order>();
        }

        public async Task<Order?> GetByIdAsync(string id)
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<Order>($"api/ordersapi/{id}");
            }
            catch
            {
                return null;
            }
        }

        public async Task<Order?> GetOrderByIdAsync(string id)
        {
            return await GetByIdAsync(id);
        }

        public async Task<Ticket?> GetTicketByIdAsync(string id)
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<Ticket>($"api/ordersapi/ticket/{id}");
            }
            catch
            {
                return null;
            }
        }

        public async Task UpdateAsync(Order order)
        {
            await _httpClient.PutAsJsonAsync("api/ordersapi", order);
        }

        public async Task UpdateStatusAsync(string orderId, string newStatus)
        {
            await _httpClient.PutAsJsonAsync("api/ordersapi/status", new
            {
                OrderId = orderId,
                NewStatus = newStatus
            });
        }
    }
}
