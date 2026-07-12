using Microsoft.EntityFrameworkCore;
using SugarCreamly.Domain.Entities;
using SugarCreamly.Domain.Interfaces;
using SugarCreamly.Infrastructure.Data;
using System.Threading.Tasks;

namespace SugarCreamly.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly SugarCreamlyDbContext _context;

        public UserRepository(SugarCreamlyDbContext context)
        {
            _context = context;
        }

        public async Task<UserAccount?> GetByEmailAsync(string email)
        {
            return await _context.UserAccounts.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<UserAccount?> GetByIdAsync(string id)
        {
            return await _context.UserAccounts.FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task CreateAsync(UserAccount user)
        {
            await _context.UserAccounts.AddAsync(user);
            await _context.SaveChangesAsync();
        }
    }
}
