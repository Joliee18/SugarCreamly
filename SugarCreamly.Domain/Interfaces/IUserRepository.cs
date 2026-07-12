using SugarCreamly.Domain.Entities;
using System.Threading.Tasks;

namespace SugarCreamly.Domain.Interfaces
{
    public interface IUserRepository
    {
        Task<UserAccount?> GetByEmailAsync(string email);
        Task<UserAccount?> GetByIdAsync(string id);
        Task CreateAsync(UserAccount user);
    }
}
