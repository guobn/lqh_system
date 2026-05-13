using System.Entity.Models;

namespace System.IService
{
    /// <summary>
    /// JWT服务接口
    /// </summary>
    public interface IJwtService
    {
        /// <summary>
        /// 生成JWT Token
        /// </summary>
        /// <param name="user">用户信息</param>
        /// <param name="roles">用户角色</param>
        /// <param name="rememberMe">是否记住登录（7天）</param>
        /// <returns>JWT Token字符串</returns>
        string GenerateToken(User user, IEnumerable<string> roles, bool rememberMe = false);

        /// <summary>
        /// 验证JWT Token
        /// </summary>
        /// <param name="token">Token字符串</param>
        /// <returns>验证结果，包含用户ID和角色信息</returns>
        TokenValidationResult ValidateToken(string token);
    }

    /// <summary>
    /// Token验证结果
    /// </summary>
    public class TokenValidationResult
    {
        public bool IsValid { get; set; }
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public List<string> Roles { get; set; } = new();
        public string? ErrorMessage { get; set; }
    }
}
