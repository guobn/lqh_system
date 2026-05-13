using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IService;

namespace BridgeVibrationDataSystem.Controllers
{
    [ApiController]
    [Route("api/maintenance-task")]
    [Authorize]
    public class MaintenanceTaskController : ControllerBase
    {
        private readonly IMaintenanceTaskService _maintenanceTaskService;

        public MaintenanceTaskController(IMaintenanceTaskService maintenanceTaskService)
        {
            _maintenanceTaskService = maintenanceTaskService;
        }

        [HttpGet]
        public async Task<IActionResult> GetList([FromQuery] MaintenanceTaskQueryRequest request)
        {
            return await ExecuteAsync(async (currentUserId, currentRoles, _) =>
            {
                var result = await _maintenanceTaskService.GetListAsync(request, currentUserId, currentRoles);
                return Ok(new { success = true, data = result });
            });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            return await ExecuteAsync(async (currentUserId, currentRoles, _) =>
            {
                var result = await _maintenanceTaskService.GetByIdAsync(id, currentUserId, currentRoles);
                if (result == null)
                {
                    return NotFound(new { success = false, message = "养护任务不存在。" });
                }

                return Ok(new { success = true, data = result });
            });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] MaintenanceTaskCreateRequest request)
        {
            return await ExecuteAsync(async (currentUserId, currentRoles, ipAddress) =>
            {
                var result = await _maintenanceTaskService.CreateAsync(request, currentUserId, currentRoles, ipAddress);
                return Ok(new { success = true, message = "养护任务创建成功。", data = result });
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] MaintenanceTaskUpdateRequest request)
        {
            return await ExecuteAsync(async (currentUserId, currentRoles, ipAddress) =>
            {
                var result = await _maintenanceTaskService.UpdateAsync(id, request, currentUserId, currentRoles, ipAddress);
                return Ok(new { success = true, message = "养护任务更新成功。", data = result });
            });
        }

        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] MaintenanceTaskStatusUpdateRequest request)
        {
            return await ExecuteAsync(async (currentUserId, currentRoles, ipAddress) =>
            {
                var result = await _maintenanceTaskService.UpdateStatusAsync(id, request, currentUserId, currentRoles, ipAddress);
                return Ok(new { success = true, message = "任务状态更新成功。", data = result });
            });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            return await ExecuteAsync(async (currentUserId, currentRoles, ipAddress) =>
            {
                await _maintenanceTaskService.DeleteAsync(id, currentUserId, currentRoles, ipAddress);
                return Ok(new { success = true, message = "养护任务删除成功。" });
            });
        }

        [HttpPost("from-alarm")]
        public async Task<IActionResult> CreateFromAlarm([FromBody] CreateMaintenanceTaskFromAlarmRequest request)
        {
            if (request == null || request.AlarmId <= 0)
            {
                return BadRequest(new { success = false, message = "报警编号不能为空。" });
            }

            return await ExecuteAsync(async (currentUserId, currentRoles, ipAddress) =>
            {
                var result = await _maintenanceTaskService.CreateFromAlarmAsync(
                    request,
                    currentUserId,
                    currentRoles,
                    ipAddress);

                return Ok(new
                {
                    success = true,
                    message = "已转为养护任务，并自动确认报警。",
                    data = new
                    {
                        alarmId = result.AlarmId,
                        taskId = result.TaskId,
                        alarmAcknowledged = result.AlarmAcknowledged,
                        task = result.Task
                    }
                });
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
