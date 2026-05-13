using System.Entity.Models;

namespace System.IService
{
    /// <summary>
    /// 用户服务接口
    /// </summary>
    public interface IUserService
    {
        /// <summary>
        /// 用户登录
        /// </summary>
        Task<LoginResult> LoginAsync(string username, string password, bool rememberMe = false);

        /// <summary>
        /// 用户登出
        /// </summary>
        Task LogoutAsync(int userId);

        /// <summary>
        /// 获取所有用户
        /// </summary>
        Task<IEnumerable<User>> GetAllUsersAsync();

        /// <summary>
        /// 根据ID获取用户
        /// </summary>
        Task<User?> GetUserByIdAsync(int id);

        /// <summary>
        /// 创建用户
        /// </summary>
        Task<User> CreateUserAsync(User user, string password);

        /// <summary>
        /// 更新用户
        /// </summary>
        Task<bool> UpdateUserAsync(User user);

        /// <summary>
        /// 删除用户
        /// </summary>
        Task<bool> DeleteUserAsync(int id);

        /// <summary>
        /// 修改密码
        /// </summary>
        Task<bool> ChangePasswordAsync(int userId, string oldPassword, string newPassword);

        /// <summary>
        /// 重置密码
        /// </summary>
        Task<bool> ResetPasswordAsync(int userId, string newPassword);

        /// <summary>
        /// 获取用户角色
        /// </summary>
        Task<IEnumerable<string>> GetUserRolesAsync(int userId);

        /// <summary>
        /// 分配角色
        /// </summary>
        Task<bool> AssignRolesAsync(int userId, IEnumerable<int> roleIds);

        /// <summary>
        /// 设置用户角色
        /// </summary>
        Task<bool> SetRolesAsync(int userId, IEnumerable<int> roleIds);
    }

    /// <summary>
    /// 登录结果
    /// </summary>
    public class LoginResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public UserInfo? UserInfo { get; set; }
        public string? Token { get; set; }
        public DateTime? ExpiresAt { get; set; }
    }

    /// <summary>
    /// 用户信息
    /// </summary>
    public class UserInfo
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public List<string> Roles { get; set; } = new();
        public DateTime? LastLoginAt { get; set; }
    }
}
