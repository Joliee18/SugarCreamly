using SugarCreamly.Domain.Entities;
using System.Threading.Tasks;

namespace SugarCreamly.Domain.Interfaces
{
    public interface IUserService
    {
        Task<UserAccount?> RegisterAsync(string username, string email, string password, string role);
        Task<UserAccount?> LoginAsync(string email, string password);
    }
}
