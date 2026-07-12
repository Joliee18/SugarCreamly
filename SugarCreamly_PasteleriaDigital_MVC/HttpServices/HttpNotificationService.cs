using SugarCreamly.Domain.Entities;
using SugarCreamly.Domain.Interfaces;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace SugarCreamly_PasteleriaDigital_MVC.HttpServices
{
    public class HttpNotificationService : INotificationService
    {
        private readonly HttpClient _httpClient;

        public HttpNotificationService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<IEnumerable<NotificationLog>> GetSentNotificationsAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<NotificationLog>>("api/inventoryapi/notifications") ?? new List<NotificationLog>();
        }

        public async Task SendEmailAsync(string to, string subject, string body)
        {
            await _httpClient.PostAsJsonAsync("api/inventoryapi/notify", new
            {
                Destination = to,
                Subject = subject,
                Message = body
            });
        }
    }
}
