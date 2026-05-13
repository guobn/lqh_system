using Microsoft.EntityFrameworkCore;
using System.Entity.Models;
using System.EntityFrameworkCore;
using System.IRepository;

namespace System.Repository
{
    /// <summary>
    /// 用户仓储实现
    /// </summary>
    public class UserRepository : Repository<User>, IUserRepository
    {
        public UserRepository(BridgeDbContext context) : base(context)
        {
        }

        public async Task<User?> GetByUsernameAsync(string username)
        {
            return await _context.Set<User>()
                .FirstOrDefaultAsync(u => u.Username == username);
        }

        public async Task<User?> GetByUsernameAndPasswordAsync(string username, string passwordHash)
        {
            return await _context.Set<User>()
                .FirstOrDefaultAsync(u => u.Username == username && u.PasswordHash == passwordHash);
        }

        public async Task<User?> GetUserWithRolesAsync(int userId)
        {
            return await _context.Set<User>()
                .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                .FirstOrDefaultAsync(u => u.UserId == userId);
        }

        public async Task<IEnumerable<User>> GetAllWithRolesAsync()
        {
            return await _context.Set<User>()
                .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                .ToListAsync();
        }

        public async Task<bool> UsernameExistsAsync(string username)
        {
            return await _context.Set<User>().AnyAsync(u => u.Username == username);
        }

        public async Task<bool> UpdateLastLoginTimeAsync(int userId)
        {
            var user = await GetByIdAsync(userId);
            if (user == null) return false;

            user.LastLoginAt = DateTime.Now;
            await UpdateAsync(user);
            return true;
        }
    }
}
