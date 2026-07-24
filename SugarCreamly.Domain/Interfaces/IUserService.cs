using SugarCreamly.Domain.Entities;
using System.Threading.Tasks;

namespace SugarCreamly.Domain.Interfaces
{
    public interface IUserService
    {
        Task<LoginResponse?> RegisterAsync(string username, string email, string password, string role);
        Task<LoginResponse?> LoginAsync(string email, string password);
    }
}
