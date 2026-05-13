using System.Entity.Models;

namespace System.IRepository
{
    /// <summary>
    /// 用户仓储接口
    /// </summary>
    public interface IUserRepository : IRepository<User>
    {
        /// <summary>
        /// 根据用户名获取用户
        /// </summary>
        Task<User?> GetByUsernameAsync(string username);

        /// <summary>
        /// 根据用户名和密码获取用户（登录用）
        /// </summary>
        Task<User?> GetByUsernameAndPasswordAsync(string username, string passwordHash);

        /// <summary>
        /// 获取用户及其角色
        /// </summary>
        Task<User?> GetUserWithRolesAsync(int userId);

        /// <summary>
        /// 获取所有用户及其角色
        /// </summary>
        Task<IEnumerable<User>> GetAllWithRolesAsync();

        /// <summary>
        /// 检查用户名是否存在
        /// </summary>
        Task<bool> UsernameExistsAsync(string username);

        /// <summary>
        /// 更新最后登录时间
        /// </summary>
        Task<bool> UpdateLastLoginTimeAsync(int userId);
    }
}
