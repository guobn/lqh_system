using System.Entity.Models;
using System.IRepository;
using System.IService;
using System.Security.Cryptography;
using System.Text;

namespace System.Service
{
    /// <summary>
    /// 用户服务实现
    /// </summary>
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IRepository<UserRole> _userRoleRepository;
        private readonly IJwtService _jwtService;

        public UserService(
            IUserRepository userRepository,
            IRepository<UserRole> userRoleRepository,
            IJwtService jwtService)
        {
            _userRepository = userRepository;
            _userRoleRepository = userRoleRepository;
            _jwtService = jwtService;
        }

        public async Task<LoginResult> LoginAsync(string username, string password, bool rememberMe = false)
        {
            var passwordHash = HashPassword(password);
            var user = await _userRepository.GetByUsernameAndPasswordAsync(username, passwordHash);

            if (user == null)
            {
                return new LoginResult
                {
                    Success = false,
                    Message = "用户名或密码错误"
                };
            }

            if (!user.IsActive)
            {
                return new LoginResult
                {
                    Success = false,
                    Message = "用户已被禁用"
                };
            }

            // 更新最后登录时间
            await _userRepository.UpdateLastLoginTimeAsync(user.UserId);

            // 获取用户角色
            var userWithRoles = await _userRepository.GetUserWithRolesAsync(user.UserId);
            var roles = userWithRoles?.UserRoles.Select(ur => ur.Role.RoleName).ToList() ?? new List<string>();

            // 生成JWT Token
            var token = _jwtService.GenerateToken(user, roles, rememberMe);

            // 计算过期时间
            var expiresAt = rememberMe
                ? DateTime.UtcNow.AddDays(7)
                : DateTime.UtcNow.AddHours(2);

            return new LoginResult
            {
                Success = true,
                Message = "登录成功",
                UserInfo = new UserInfo
                {
                    UserId = user.UserId,
                    Username = user.Username,
                    FullName = user.FullName,
                    Email = user.Email,
                    Phone = user.Phone,
                    Roles = roles,
                    LastLoginAt = user.LastLoginAt
                },
                Token = token,
                ExpiresAt = expiresAt
            };
        }

        public async Task LogoutAsync(int userId)
        {
            // 可以在这里实现登出逻辑，如清除Token等
            await Task.CompletedTask;
        }

        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            return await _userRepository.GetAllWithRolesAsync();
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
            return await _userRepository.GetUserWithRolesAsync(id);
        }

        public async Task<User> CreateUserAsync(User user, string password)
        {
            if (await _userRepository.UsernameExistsAsync(user.Username))
            {
                throw new Exception("用户名已存在");
            }

            user.PasswordHash = HashPassword(password);
            user.CreatedAt = DateTime.Now;
            user.IsActive = true;

            return await _userRepository.AddAsync(user);
        }

        public async Task<bool> UpdateUserAsync(User user)
        {
            var existing = await _userRepository.GetByIdAsync(user.UserId);
            if (existing == null) return false;

            // 更新现有实体的属性，避免实体追踪冲突
            existing.Username = user.Username;
            existing.FullName = user.FullName;
            existing.Email = user.Email;
            existing.Phone = user.Phone;
            existing.IsActive = user.IsActive;
            // 保留原有密码

            await _userRepository.UpdateAsync(existing);
            return true;
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            return await _userRepository.DeleteByIdAsync(id);
        }

        public async Task<bool> ChangePasswordAsync(int userId, string oldPassword, string newPassword)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null) return false;

            var oldPasswordHash = HashPassword(oldPassword);
            if (user.PasswordHash != oldPasswordHash)
            {
                return false;
            }

            user.PasswordHash = HashPassword(newPassword);
            await _userRepository.UpdateAsync(user);
            return true;
        }

        public async Task<bool> ResetPasswordAsync(int userId, string newPassword)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null) return false;

            user.PasswordHash = HashPassword(newPassword);
            await _userRepository.UpdateAsync(user);
            return true;
        }

        public async Task<IEnumerable<string>> GetUserRolesAsync(int userId)
        {
            var user = await _userRepository.GetUserWithRolesAsync(userId);
            return user?.UserRoles.Select(ur => ur.Role.RoleName).ToList() ?? new List<string>();
        }

        public async Task<bool> AssignRolesAsync(int userId, IEnumerable<int> roleIds)
        {
            var user = await _userRepository.GetUserWithRolesAsync(userId);
            if (user == null) return false;

            var existingRoleIds = user.UserRoles.Select(ur => ur.RoleId).ToHashSet();
            var newUserRoles = roleIds
                .Distinct()
                .Where(roleId => !existingRoleIds.Contains(roleId))
                .Select(roleId => new UserRole
                {
                    UserId = userId,
                    RoleId = roleId
                })
                .ToList();

            if (newUserRoles.Count > 0)
            {
                await _userRoleRepository.AddRangeAsync(newUserRoles);
            }

            return true;
        }

        public async Task<bool> SetRolesAsync(int userId, IEnumerable<int> roleIds)
        {
            var user = await _userRepository.GetUserWithRolesAsync(userId);
            if (user == null) return false;

            var targetRoleIds = (roleIds ?? Enumerable.Empty<int>()).Distinct().ToHashSet();
            var existingUserRoles = user.UserRoles.ToList();

            var rolesToRemove = existingUserRoles
                .Where(ur => !targetRoleIds.Contains(ur.RoleId))
                .ToList();

            if (rolesToRemove.Count > 0)
            {
                await _userRoleRepository.DeleteRangeAsync(rolesToRemove);
            }

            var existingRoleIds = existingUserRoles.Select(ur => ur.RoleId).ToHashSet();
            var rolesToAdd = targetRoleIds
                .Where(roleId => !existingRoleIds.Contains(roleId))
                .Select(roleId => new UserRole
                {
                    UserId = userId,
                    RoleId = roleId
                })
                .ToList();

            if (rolesToAdd.Count > 0)
            {
                await _userRoleRepository.AddRangeAsync(rolesToAdd);
            }

            return true;
        }

        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }
    }
}
