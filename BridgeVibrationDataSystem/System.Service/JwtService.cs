using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.Entity.Models;
using System.IdentityModel.Tokens.Jwt;
using System.IService;
using System.Security.Claims;
using System.Text;

namespace System.Service
{
    /// <summary>
    /// JWT服务实现
    /// </summary>
    public class JwtService : IJwtService
    {
        private readonly IConfiguration _configuration;
        private readonly string _secretKey;
        private readonly string _issuer;
        private readonly string _audience;
        private readonly int _expirationMinutes;
        private readonly int _rememberMeExpirationDays;

        public JwtService(IConfiguration configuration)
        {
            _configuration = configuration;
            _secretKey = configuration["JwtSettings:SecretKey"]!;
            _issuer = configuration["JwtSettings:Issuer"]!;
            _audience = configuration["JwtSettings:Audience"]!;
            _expirationMinutes = int.Parse(configuration["JwtSettings:ExpirationMinutes"]!);
            _rememberMeExpirationDays = int.Parse(configuration["JwtSettings:RememberMeExpirationDays"]!);
        }

        public string GenerateToken(User user, IEnumerable<string> roles, bool rememberMe = false)
        {
            // 创建安全密钥
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            // 创建声明列表
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.UserId.ToString()),
                new Claim(JwtRegisteredClaimNames.UniqueName, user.Username),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Iat, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64),
                new Claim("FullName", user.FullName ?? ""),
                new Claim("Email", user.Email ?? "")
            };

            // 添加角色声明
            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            // 设置过期时间
            var expiration = rememberMe
                ? DateTime.UtcNow.AddDays(_rememberMeExpirationDays)
                : DateTime.UtcNow.AddMinutes(_expirationMinutes);

            // 创建JWT Token
            var token = new JwtSecurityToken(
                issuer: _issuer,
                audience: _audience,
                claims: claims,
                expires: expiration,
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public IService.TokenValidationResult ValidateToken(string token)
        {
            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var validationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = _issuer,
                    ValidAudience = _audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey)),
                    ClockSkew = TimeSpan.Zero
                };

                var principal = tokenHandler.ValidateToken(token, validationParameters, out var validatedToken);
                var jwtToken = (JwtSecurityToken)validatedToken;

                // 提取用户信息
                var userId = int.Parse(principal.FindFirst(JwtRegisteredClaimNames.Sub)?.Value ?? "0");
                var username = principal.FindFirst(JwtRegisteredClaimNames.UniqueName)?.Value ?? "";
                var roles = principal.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();

                return new IService.TokenValidationResult
                {
                    IsValid = true,
                    UserId = userId,
                    Username = username,
                    Roles = roles
                };
            }
            catch (SecurityTokenExpiredException)
            {
                return new IService.TokenValidationResult
                {
                    IsValid = false,
                    ErrorMessage = "Token已过期"
                };
            }
            catch (SecurityTokenInvalidSignatureException)
            {
                return new IService.TokenValidationResult
                {
                    IsValid = false,
                    ErrorMessage = "Token签名无效"
                };
            }
            catch (Exception ex)
            {
                return new IService.TokenValidationResult
                {
                    IsValid = false,
                    ErrorMessage = $"Token验证失败: {ex.Message}"
                };
            }
        }
    }
}
