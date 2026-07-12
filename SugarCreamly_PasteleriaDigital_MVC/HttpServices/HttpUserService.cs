using SugarCreamly.Domain.Entities;
using SugarCreamly.Domain.Interfaces;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace SugarCreamly_PasteleriaDigital_MVC.HttpServices
{
    public class HttpUserService : IUserService
    {
        private readonly HttpClient _httpClient;

        public HttpUserService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<UserAccount?> RegisterAsync(string username, string email, string password, string role)
        {
            var response = await _httpClient.PostAsJsonAsync("api/usersapi/register", new
            {
                Username = username,
                Email = email,
                Password = password,
                Role = role
            });

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<UserAccount>();
            }
            return null;
        }

        public async Task<UserAccount?> LoginAsync(string email, string password)
        {
            var response = await _httpClient.PostAsJsonAsync("api/usersapi/login", new
            {
                Email = email,
                Password = password
            });

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<UserAccount>();
            }
            return null;
        }
    }
}
