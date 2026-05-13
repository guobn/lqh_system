using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IService;

namespace BridgeVibrationDataSystem.Controllers
{
    [ApiController]
    [Route("api/system-log")]
    [Authorize]
    public class SystemLogController : ControllerBase
    {
        private readonly ISystemLogService _systemLogService;

        public SystemLogController(ISystemLogService systemLogService)
        {
            _systemLogService = systemLogService;
        }

        [HttpGet]
        public async Task<IActionResult> GetList([FromQuery] SystemLogQueryRequest request)
        {
            return await ExecuteAsync(async (currentUserId, currentRoles) =>
            {
                var result = await _systemLogService.GetListAsync(request, currentUserId, currentRoles);
                return Ok(new { success = true, data = result });
            });
        }

        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetById(long id)
        {
            return await ExecuteAsync(async (currentUserId, currentRoles) =>
            {
                var result = await _systemLogService.GetByIdAsync(id, currentUserId, currentRoles);
                if (result == null)
                {
                    return NotFound(new { success = false, message = "日志不存在。" });
                }

                return Ok(new { success = true, data = result });
            });
        }

        private async Task<IActionResult> ExecuteAsync(
            Func<int, IEnumerable<string>, Task<IActionResult>> action)
        {
            var userIdClaim = User.FindFirst(JwtRegisteredClaimNames.Sub)
                ?? User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var currentUserId))
            {
                return Unauthorized(new { success = false, message = "无法识别当前登录用户。" });
            }

            var currentRoles = User.FindAll(ClaimTypes.Role).Select(item => item.Value);

            try
            {
                return await action(currentUserId, currentRoles);
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { success = false, message = ex.Message });
            }
        }
    }
}
