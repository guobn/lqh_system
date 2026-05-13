using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Entity.Models;
using System.IService;

namespace BridgeVibrationDataSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ISystemLogService _systemLogService;
        private readonly IMyWorkspaceService _myWorkspaceService;

        public UserController(
            IUserService userService,
            ISystemLogService systemLogService,
            IMyWorkspaceService myWorkspaceService)
        {
            _userService = userService;
            _systemLogService = systemLogService;
            _myWorkspaceService = myWorkspaceService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _userService.GetAllUsersAsync();
            return Ok(new
            {
                success = true,
                data = users.Select(ToUserDto)
            });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null)
            {
                return NotFound(new { success = false, message = "用户不存在。" });
            }

            return Ok(new { success = true, data = ToUserDto(user) });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUserRequest request)
        {
            try
            {
                var user = new User
                {
                    Username = request.Username,
                    FullName = request.FullName,
                    Email = request.Email,
                    Phone = request.Phone
                };

                var created = await _userService.CreateUserAsync(user, request.Password);
                var roleIds = request.RoleIds?.Any() == true ? request.RoleIds : new List<int> { 4 };
                await _userService.AssignRolesAsync(created.UserId, roleIds);
                var createdWithRoles = await _userService.GetUserByIdAsync(created.UserId);

                await _systemLogService.WriteAsync(
                    GetCurrentUserId(),
                    "UserCreate",
                    $"创建用户ID:{created.UserId};用户名:{created.Username};角色IDs:{string.Join(",", roleIds)}",
                    GetRequestIpAddress());

                return CreatedAtAction(nameof(GetById), new { id = created.UserId },
                    new { success = true, data = createdWithRoles != null ? ToUserDto(createdWithRoles) : null });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] User user)
        {
            if (id != user.UserId)
            {
                return BadRequest(new { success = false, message = "ID 不一致。" });
            }

            var result = await _userService.UpdateUserAsync(user);
            if (!result)
            {
                return NotFound(new { success = false, message = "用户不存在。" });
            }

            await _systemLogService.WriteAsync(
                GetCurrentUserId(),
                "UserUpdate",
                $"更新用户ID:{user.UserId};用户名:{user.Username}",
                GetRequestIpAddress());

            return Ok(new { success = true, message = "更新成功" });
        }

        [HttpPut("{id}/roles")]
        public async Task<IActionResult> UpdateRoles(int id, [FromBody] UpdateUserRolesRequest request)
        {
            var roleIds = request.RoleIds ?? new List<int>();
            var result = await _userService.SetRolesAsync(id, roleIds);
            if (!result)
            {
                return NotFound(new { success = false, message = "用户不存在。" });
            }

            await _systemLogService.WriteAsync(
                GetCurrentUserId(),
                "UserUpdateRoles",
                $"更新用户角色, 用户ID:{id};角色IDs:{string.Join(",", roleIds)}",
                GetRequestIpAddress());

            return Ok(new { success = true, message = "角色更新成功" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _userService.DeleteUserAsync(id);
            if (!result)
            {
                return NotFound(new { success = false, message = "用户不存在。" });
            }

            await _systemLogService.WriteAsync(
                GetCurrentUserId(),
                "UserDelete",
                $"删除用户ID:{id}",
                GetRequestIpAddress());

            return Ok(new { success = true, message = "删除成功" });
        }

        [HttpPost("{id}/change-password")]
        public async Task<IActionResult> ChangePassword(int id, [FromBody] ChangePasswordRequest request)
        {
            var result = await _userService.ChangePasswordAsync(id, request.OldPassword, request.NewPassword);
            if (!result)
            {
                return BadRequest(new { success = false, message = "原密码错误或用户不存在。" });
            }

            await _systemLogService.WriteAsync(
                GetCurrentUserId(),
                "UserChangePassword",
                $"修改密码, 用户ID:{id}",
                GetRequestIpAddress());

            return Ok(new { success = true, message = "密码修改成功" });
        }

        [HttpPost("{id}/reset-password")]
        public async Task<IActionResult> ResetPassword(int id, [FromBody] ResetPasswordRequest request)
        {
            var result = await _userService.ResetPasswordAsync(id, request.NewPassword);
            if (!result)
            {
                return NotFound(new { success = false, message = "用户不存在。" });
            }

            await _systemLogService.WriteAsync(
                GetCurrentUserId(),
                "UserResetPassword",
                $"重置密码, 用户ID:{id}",
                GetRequestIpAddress());

            return Ok(new { success = true, message = "密码重置成功" });
        }

        [HttpGet("{id}/roles")]
        public async Task<IActionResult> GetRoles(int id)
        {
            var roles = await _userService.GetUserRolesAsync(id);
            return Ok(new { success = true, data = roles });
        }

        [Authorize]
        [HttpGet("me")]
        public async Task<IActionResult> GetCurrentUserProfile()
        {
            var currentUserId = GetCurrentUserId();
            if (!currentUserId.HasValue)
            {
                return Unauthorized(new { success = false, message = "当前登录状态无效，请重新登录。" });
            }

            var profile = await _myWorkspaceService.GetProfileAsync(currentUserId.Value);
            if (profile == null)
            {
                return NotFound(new { success = false, message = "当前用户不存在。" });
            }

            return Ok(new { success = true, data = profile });
        }

        [Authorize]
        [HttpGet("me/tasks")]
        public async Task<IActionResult> GetMyTasks([FromQuery] MyWorkspaceTaskQueryRequest request)
        {
            var currentUserId = GetCurrentUserId();
            if (!currentUserId.HasValue)
            {
                return Unauthorized(new { success = false, message = "当前登录状态无效，请重新登录。" });
            }

            try
            {
                var tasks = await _myWorkspaceService.GetMyTasksAsync(currentUserId.Value, request);
                return Ok(new { success = true, data = tasks });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [Authorize]
        [HttpGet("me/records")]
        public async Task<IActionResult> GetMyRecords([FromQuery] MyWorkspaceRecordQueryRequest request)
        {
            var currentUserId = GetCurrentUserId();
            if (!currentUserId.HasValue)
            {
                return Unauthorized(new { success = false, message = "当前登录状态无效，请重新登录。" });
            }

            try
            {
                var records = await _myWorkspaceService.GetMyRecordsAsync(currentUserId.Value, request);
                return Ok(new { success = true, data = records });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [Authorize]
        [HttpPost("me/change-password")]
        public async Task<IActionResult> ChangeMyPassword([FromBody] ChangePasswordRequest request)
        {
            var currentUserId = GetCurrentUserId();
            if (!currentUserId.HasValue)
            {
                return Unauthorized(new { success = false, message = "当前登录状态无效，请重新登录。" });
            }

            if (string.IsNullOrWhiteSpace(request.OldPassword) || string.IsNullOrWhiteSpace(request.NewPassword))
            {
                return BadRequest(new { success = false, message = "原密码和新密码不能为空。" });
            }

            var result = await _userService.ChangePasswordAsync(currentUserId.Value, request.OldPassword, request.NewPassword);
            if (!result)
            {
                return BadRequest(new { success = false, message = "原密码错误或用户不存在。" });
            }

            await _systemLogService.WriteAsync(
                currentUserId.Value,
                "UserChangePassword",
                $"修改个人密码, 用户ID:{currentUserId.Value}",
                GetRequestIpAddress());

            return Ok(new { success = true, message = "密码修改成功" });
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

        private static UserDto ToUserDto(User user)
        {
            var userRoles = user.UserRoles?.ToList() ?? new List<UserRole>();
            return new UserDto
            {
                UserId = user.UserId,
                Username = user.Username,
                FullName = user.FullName,
                Email = user.Email,
                Phone = user.Phone,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt,
                LastLoginAt = user.LastLoginAt,
                Roles = userRoles
                    .Where(ur => ur.Role != null)
                    .Select(ur => ur.Role.RoleName)
                    .ToList(),
                RoleIds = userRoles.Select(ur => ur.RoleId).ToList()
            };
        }
    }

    public class CreateUserRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public List<int>? RoleIds { get; set; }
    }

    public class ChangePasswordRequest
    {
        public string OldPassword { get; set; } = string.Empty;
        public string NewPassword { get; set; } = string.Empty;
    }

    public class ResetPasswordRequest
    {
        public string NewPassword { get; set; } = string.Empty;
    }

    public class UpdateUserRolesRequest
    {
        public List<int> RoleIds { get; set; } = new();
    }

    public class UserDto
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? LastLoginAt { get; set; }
        public List<string> Roles { get; set; } = new();
        public List<int> RoleIds { get; set; } = new();
    }
}
