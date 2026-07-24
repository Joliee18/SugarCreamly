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
            return await _httpClient.GetFromJsonAsync<List<NotificationLog>>("api/inventory/notifications") ?? new List<NotificationLog>();
        }

        public async Task SendEmailAsync(string to, string subject, string body)
        {
            await _httpClient.PostAsJsonAsync("api/inventory/notify", new
            {
                Destination = to,
                Subject = subject,
                Message = body
            });
        }

        public async Task SendSmsAsync(string number, string message)
        {
            await _httpClient.PostAsJsonAsync("api/inventory/notify-sms", new
            {
                Number = number,
                Message = message
            });
        }

        public async Task SendAdminAlertAsync(string subject, string message)
        {
            await _httpClient.PostAsJsonAsync("api/inventory/notify-admin", new
            {
                Subject = subject,
                Message = message
            });
        }
    }
}
