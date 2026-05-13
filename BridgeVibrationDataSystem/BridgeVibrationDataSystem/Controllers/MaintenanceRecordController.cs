using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IService;

namespace BridgeVibrationDataSystem.Controllers
{
    [ApiController]
    [Route("api/maintenance-record")]
    [Authorize]
    public class MaintenanceRecordController : ControllerBase
    {
        private readonly IMaintenanceRecordService _maintenanceRecordService;

        public MaintenanceRecordController(IMaintenanceRecordService maintenanceRecordService)
        {
            _maintenanceRecordService = maintenanceRecordService;
        }

        [HttpGet]
        public async Task<IActionResult> GetList([FromQuery] MaintenanceRecordQueryRequest request)
        {
            return await ExecuteAsync(async (currentUserId, currentRoles, _) =>
            {
                var result = await _maintenanceRecordService.GetListAsync(request, currentUserId, currentRoles);
                return Ok(new { success = true, data = result });
            });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            return await ExecuteAsync(async (currentUserId, currentRoles, _) =>
            {
                var result = await _maintenanceRecordService.GetByIdAsync(id, currentUserId, currentRoles);
                if (result == null)
                {
                    return NotFound(new { success = false, message = "维修记录不存在。" });
                }

                return Ok(new { success = true, data = result });
            });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] MaintenanceRecordCreateRequest request)
        {
            return await ExecuteAsync(async (currentUserId, currentRoles, ipAddress) =>
            {
                var result = await _maintenanceRecordService.CreateAsync(request, currentUserId, currentRoles, ipAddress);
                return Ok(new { success = true, message = "维修记录创建成功。", data = result });
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] MaintenanceRecordUpdateRequest request)
        {
            return await ExecuteAsync(async (currentUserId, currentRoles, ipAddress) =>
            {
                var result = await _maintenanceRecordService.UpdateAsync(id, request, currentUserId, currentRoles, ipAddress);
                return Ok(new { success = true, message = "维修记录更新成功。", data = result });
            });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            return await ExecuteAsync(async (currentUserId, currentRoles, ipAddress) =>
            {
                await _maintenanceRecordService.DeleteAsync(id, currentUserId, currentRoles, ipAddress);
                return Ok(new { success = true, message = "维修记录删除成功。" });
            });
        }

        private async Task<IActionResult> ExecuteAsync(
            Func<int, IEnumerable<string>, string?, Task<IActionResult>> action)
        {
            var userIdClaim = User.FindFirst(JwtRegisteredClaimNames.Sub)
                ?? User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var currentUserId))
            {
                return Unauthorized(new { success = false, message = "当前登录状态无效，请重新登录。" });
            }

            var currentRoles = User.FindAll(ClaimTypes.Role).Select(item => item.Value);
            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();

            try
            {
                return await action(currentUserId, currentRoles, ipAddress);
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { success = false, message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { success = false, message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
    }
}
