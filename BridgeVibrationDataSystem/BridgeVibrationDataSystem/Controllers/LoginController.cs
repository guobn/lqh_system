using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using System.IService;
using System.Entity.Models;

namespace BridgeVibrationDataSystem.Controllers
{
    public class LoginRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool RememberMe { get; set; } = false;
    }

    public class LoginResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? Token { get; set; }
        public DateTime? ExpiresAt { get; set; }
        public UserInfoDto? UserInfo { get; set; }
    }

    public class UserInfoDto
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public List<string> Roles { get; set; } = new();
    }

    public class ApiResult<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
    }

    public class RegisterRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string ConfirmPassword { get; set; } = string.Empty;
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
    }

    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IJwtService _jwtService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<LoginController> _logger;
        private readonly ISystemLogService _systemLogService;

        public LoginController(
            IUserService userService,
            IJwtService jwtService,
            IConfiguration configuration,
            ILogger<LoginController> logger,
            ISystemLogService systemLogService)
        {
            _userService = userService;
            _jwtService = jwtService;
            _configuration = configuration;
            _logger = logger;
            _systemLogService = systemLogService;
        }

        [HttpPost]
        public async Task<IActionResult> UserLogin([FromBody] LoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new ApiResult<string>
                {
                    Success = false,
                    Message = "用户名和密码不能为空。"
                });
            }

            try
            {
                var result = await _userService.LoginAsync(request.Username, request.Password, request.RememberMe);

                if (!result.Success || result.Token == null)
                {
                    await _systemLogService.WriteAsync(
                        null,
                        "LoginFailed",
                        $"用户名:{request.Username};结果:{result.Message}",
                        GetRequestIpAddress());

                    _logger.LogWarning("登录失败: {Username}, 结果: {Message}", request.Username, result.Message);
                    return BadRequest(new ApiResult<string>
                    {
                        Success = false,
                        Message = result.Message
                    });
                }

                await _systemLogService.WriteAsync(
                    result.UserInfo?.UserId,
                    "LoginSuccess",
                    $"用户名:{request.Username};记住登录:{request.RememberMe}",
                    GetRequestIpAddress());

                _logger.LogInformation("登录成功: {Username}, 记住登录: {RememberMe}", request.Username, request.RememberMe);
                return Ok(ToLoginResponse(result, "登录成功"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "登录处理发生异常: {Username}", request.Username);
                return StatusCode(500, new ApiResult<string>
                {
                    Success = false,
                    Message = "登录失败，服务器内部错误。"
                });
            }
        }

        [HttpGet("me")]
        [Microsoft.AspNetCore.Authorization.Authorize]
        public async Task<IActionResult> GetCurrentUser()
        {
            try
            {
                var userIdClaim = User.FindFirst(JwtRegisteredClaimNames.Sub)
                    ?? User.FindFirst(ClaimTypes.NameIdentifier);

                if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId))
                {
                    return Unauthorized(new ApiResult<string>
                    {
                        Success = false,
                        Message = "当前登录状态无效。"
                    });
                }

                var user = await _userService.GetUserByIdAsync(userId);
                if (user == null)
                {
                    return NotFound(new ApiResult<string>
                    {
                        Success = false,
                        Message = "用户不存在。"
                    });
                }

                var roles = await _userService.GetUserRolesAsync(userId);

                return Ok(new ApiResult<UserInfoDto>
                {
                    Success = true,
                    Message = "获取成功",
                    Data = new UserInfoDto
                    {
                        UserId = user.UserId,
                        Username = user.Username,
                        FullName = user.FullName,
                        Email = user.Email,
                        Phone = user.Phone,
                        Roles = roles.ToList()
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取当前用户信息发生异常");
                return StatusCode(500, new ApiResult<string>
                {
                    Success = false,
                    Message = "获取当前用户信息失败。"
                });
            }
        }

        [HttpPost("refresh")]
        [Microsoft.AspNetCore.Authorization.Authorize]
        public async Task<IActionResult> RefreshToken()
        {
            try
            {
                var userIdClaim = User.FindFirst(JwtRegisteredClaimNames.Sub)
                    ?? User.FindFirst(ClaimTypes.NameIdentifier);

                if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId))
                {
                    return Unauthorized(new ApiResult<string>
                    {
                        Success = false,
                        Message = "当前登录状态无效。"
                    });
                }

                var user = await _userService.GetUserByIdAsync(userId);
                if (user == null)
                {
                    return NotFound(new ApiResult<string>
                    {
                        Success = false,
                        Message = "用户不存在。"
                    });
                }

                var roles = await _userService.GetUserRolesAsync(userId);
                var tokenExpiration = User.FindFirst("exp")?.Value;
                var rememberMe = false;
                if (tokenExpiration != null && long.TryParse(tokenExpiration, out var exp))
                {
                    var expDate = DateTimeOffset.FromUnixTimeSeconds(exp).UtcDateTime;
                    var issuedAt = User.FindFirst("iat")?.Value;
                    if (issuedAt != null && long.TryParse(issuedAt, out var iat))
                    {
                        var iatDate = DateTimeOffset.FromUnixTimeSeconds(iat).UtcDateTime;
                        var duration = expDate - iatDate;
                        rememberMe = duration.TotalDays >= 6;
                    }
                }

                var roleList = roles.ToList();
                var token = _jwtService.GenerateToken(user, roleList, rememberMe);
                var expiresAt = rememberMe
                    ? DateTime.UtcNow.AddDays(7)
                    : DateTime.UtcNow.AddHours(2);

                await _systemLogService.WriteAsync(
                    userId,
                    "RefreshToken",
                    $"用户名:{user.Username};记住登录:{rememberMe}",
                    GetRequestIpAddress());

                return Ok(new LoginResponse
                {
                    Success = true,
                    Message = "Token 刷新成功",
                    Token = token,
                    ExpiresAt = expiresAt,
                    UserInfo = new UserInfoDto
                    {
                        UserId = user.UserId,
                        Username = user.Username,
                        FullName = user.FullName,
                        Email = user.Email,
                        Phone = user.Phone,
                        Roles = roleList
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "刷新 Token 发生异常");
                return StatusCode(500, new ApiResult<string>
                {
                    Success = false,
                    Message = "刷新 Token 失败。"
                });
            }
        }

        [HttpPost("logout")]
        [Microsoft.AspNetCore.Authorization.Authorize]
        public async Task<IActionResult> Logout()
        {
            var currentUserId = GetCurrentUserId();
            await _systemLogService.WriteAsync(
                currentUserId,
                "Logout",
                currentUserId.HasValue ? $"用户ID:{currentUserId.Value}" : "未识别到当前用户",
                GetRequestIpAddress());

            return Ok(new ApiResult<string>
            {
                Success = true,
                Message = "退出成功"
            });
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new ApiResult<string>
                {
                    Success = false,
                    Message = "用户名和密码不能为空。"
                });
            }

            if (request.Password != request.ConfirmPassword)
            {
                return BadRequest(new ApiResult<string>
                {
                    Success = false,
                    Message = "两次输入的密码不一致。"
                });
            }

            if (request.Password.Length < 6)
            {
                return BadRequest(new ApiResult<string>
                {
                    Success = false,
                    Message = "密码长度不能少于 6 位。"
                });
            }

            try
            {
                var existingUsers = await _userService.GetAllUsersAsync();
                if (existingUsers.Any(u => u.Username.ToLower() == request.Username.ToLower()))
                {
                    return BadRequest(new ApiResult<string>
                    {
                        Success = false,
                        Message = "用户名已存在。"
                    });
                }

                var newUser = new User
                {
                    Username = request.Username,
                    FullName = request.FullName,
                    Email = request.Email,
                    Phone = request.Phone,
                    IsActive = true,
                    CreatedAt = DateTime.Now
                };

                var createdUser = await _userService.CreateUserAsync(newUser, request.Password);
                await _userService.AssignRolesAsync(createdUser.UserId, new List<int> { 4 });

                await _systemLogService.WriteAsync(
                    createdUser.UserId,
                    "Register",
                    $"用户ID:{createdUser.UserId};用户名:{createdUser.Username}",
                    GetRequestIpAddress());

                _logger.LogInformation("注册成功: {Username}", request.Username);

                return Ok(new ApiResult<object>
                {
                    Success = true,
                    Message = "注册成功",
                    Data = new
                    {
                        UserId = createdUser.UserId,
                        Username = createdUser.Username,
                        FullName = createdUser.FullName
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "注册处理发生异常: {Username}", request.Username);
                return StatusCode(500, new ApiResult<string>
                {
                    Success = false,
                    Message = "注册失败，服务器内部错误。"
                });
            }
        }

        private int? GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(JwtRegisteredClaimNames.Sub)
                ?? User.FindFirst(ClaimTypes.NameIdentifier);

            return userIdClaim != null && int.TryParse(userIdClaim.Value, out var userId)
                ? userId
                : null;
        }

        private string? GetRequestIpAddress()
        {
            return HttpContext.Connection.RemoteIpAddress?.ToString();
        }

        private static LoginResponse ToLoginResponse(LoginResult result, string message)
        {
            return new LoginResponse
            {
                Success = true,
                Message = message,
                Token = result.Token,
                ExpiresAt = result.ExpiresAt,
                UserInfo = result.UserInfo != null ? new UserInfoDto
                {
                    UserId = result.UserInfo.UserId,
                    Username = result.UserInfo.Username,
                    FullName = result.UserInfo.FullName,
                    Email = result.UserInfo.Email,
                    Phone = result.UserInfo.Phone,
                    Roles = result.UserInfo.Roles
                } : null
            };
        }
    }
}
