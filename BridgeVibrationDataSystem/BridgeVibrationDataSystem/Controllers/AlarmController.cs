using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Entity.Models;
using System.IService;

namespace BridgeVibrationDataSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AlarmController : ControllerBase
    {
        private readonly IAlarmService _alarmService;
        private readonly ISystemLogService _systemLogService;

        public AlarmController(IAlarmService alarmService, ISystemLogService systemLogService)
        {
            _alarmService = alarmService;
            _systemLogService = systemLogService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] int? bridgeId = null,
            [FromQuery] int? sensorId = null,
            [FromQuery] bool? isAcknowledged = null)
        {
            try
            {
                IEnumerable<AlarmRecord> alarms;

                if (bridgeId.HasValue)
                {
                    alarms = await _alarmService.GetAlarmsByBridgeIdAsync(bridgeId.Value);
                }
                else if (sensorId.HasValue)
                {
                    alarms = await _alarmService.GetAlarmsBySensorIdAsync(sensorId.Value);
                }
                else
                {
                    alarms = await _alarmService.GetAllAlarmsAsync();
                }

                if (isAcknowledged.HasValue)
                {
                    alarms = alarms.Where(a => a.IsAcknowledged == isAcknowledged.Value);
                }

                var alarmDtos = alarms.Select(ToAlarmDto);
                return Ok(new { success = true, data = alarmDtos });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"获取报警列表失败: {ex.Message}" });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var alarm = await _alarmService.GetAlarmByIdAsync(id);
            if (alarm == null)
            {
                return NotFound(new { success = false, message = "报警不存在。" });
            }

            return Ok(new { success = true, data = ToAlarmDto(alarm) });
        }

        [HttpGet("statistics")]
        public async Task<IActionResult> GetStatistics()
        {
            var statistics = await _alarmService.GetAlarmStatisticsAsync();
            return Ok(new { success = true, data = statistics });
        }

        [HttpGet("latest/{count}")]
        public async Task<IActionResult> GetLatest(int count)
        {
            var alarms = await _alarmService.GetLatestAlarmsAsync(count);
            return Ok(new { success = true, data = alarms.Select(ToAlarmDto) });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AlarmRecord alarm)
        {
            try
            {
                var created = await _alarmService.CreateAlarmAsync(alarm);
                return CreatedAtAction(nameof(GetById), new { id = created.AlarmId },
                    new { success = true, data = ToAlarmDto(created) });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpPut("{id}/acknowledge")]
        public async Task<IActionResult> Acknowledge(int id, [FromBody] AcknowledgeRequest request)
        {
            var result = await _alarmService.AcknowledgeAlarmAsync(id, request.AcknowledgedBy);
            if (!result)
            {
                return NotFound(new { success = false, message = "报警不存在。" });
            }

            await _systemLogService.WriteAsync(
                request.AcknowledgedBy,
                "AlarmAcknowledge",
                $"报警ID:{id};确认人:{request.AcknowledgedBy}",
                GetRequestIpAddress());

            return Ok(new { success = true, message = "报警确认成功" });
        }

        [HttpPut("batch/acknowledge")]
        public async Task<IActionResult> BatchAcknowledge([FromBody] BatchAcknowledgeRequest request)
        {
            var result = await _alarmService.BatchAcknowledgeAlarmsAsync(request.AlarmIds, request.AcknowledgedBy);
            if (!result)
            {
                return BadRequest(new { success = false, message = "批量确认报警失败。" });
            }

            await _systemLogService.WriteAsync(
                request.AcknowledgedBy,
                "AlarmBatchAcknowledge",
                $"报警IDs:{string.Join(",", request.AlarmIds)};确认人:{request.AcknowledgedBy}",
                GetRequestIpAddress());

            return Ok(new { success = true, message = $"成功确认 {request.AlarmIds.Count()} 条报警" });
        }

        [HttpPut("{id}/resolve")]
        public async Task<IActionResult> Resolve(int id, [FromBody] ResolveRequest request)
        {
            var result = await _alarmService.ResolveAlarmAsync(id, request.Resolution);
            if (!result)
            {
                return NotFound(new { success = false, message = "报警不存在。" });
            }

            await _systemLogService.WriteAsync(
                GetCurrentUserId(),
                "AlarmResolve",
                $"报警ID:{id};处理结果:{request.Resolution}",
                GetRequestIpAddress());

            return Ok(new { success = true, message = "报警处理成功" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _alarmService.DeleteAlarmAsync(id);
            if (!result)
            {
                return NotFound(new { success = false, message = "报警不存在。" });
            }

            await _systemLogService.WriteAsync(
                GetCurrentUserId(),
                "AlarmDelete",
                $"报警ID:{id}",
                GetRequestIpAddress());

            return Ok(new { success = true, message = "删除成功" });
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

        private static AlarmDto ToAlarmDto(AlarmRecord alarm)
        {
            return new AlarmDto
            {
                AlarmId = alarm.AlarmId,
                AlarmTime = alarm.AlarmTime,
                AlarmType = alarm.AlarmType,
                AlarmLevel = alarm.AlarmLevel,
                Message = alarm.Message,
                Value = alarm.Value,
                Threshold = alarm.Threshold,
                BridgeId = alarm.BridgeId,
                SensorId = alarm.SensorId,
                IsAcknowledged = alarm.IsAcknowledged,
                AcknowledgedBy = alarm.AcknowledgedBy,
                AcknowledgedTime = alarm.AcknowledgedTime,
                Resolved = alarm.Resolved,
                Resolution = alarm.Resolution,
                Sensor = alarm.Sensor != null ? new SensorInfoDto
                {
                    SensorId = alarm.Sensor.SensorId,
                    SensorCode = alarm.Sensor.SensorCode,
                    Location = alarm.Sensor.Location
                } : null,
                Bridge = alarm.Bridge != null ? new BridgeInfoDto
                {
                    BridgeId = alarm.Bridge.BridgeId,
                    BridgeName = alarm.Bridge.BridgeName,
                    Location = alarm.Bridge.Location
                } : null
            };
        }
    }

    public class AlarmDto
    {
        public int AlarmId { get; set; }
        public DateTime AlarmTime { get; set; }
        public string AlarmType { get; set; } = string.Empty;
        public string AlarmLevel { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public decimal? Value { get; set; }
        public decimal? Threshold { get; set; }
        public int BridgeId { get; set; }
        public int? SensorId { get; set; }
        public bool IsAcknowledged { get; set; }
        public int? AcknowledgedBy { get; set; }
        public DateTime? AcknowledgedTime { get; set; }
        public bool Resolved { get; set; }
        public string? Resolution { get; set; }
        public SensorInfoDto? Sensor { get; set; }
        public BridgeInfoDto? Bridge { get; set; }
    }

    public class SensorInfoDto
    {
        public int SensorId { get; set; }
        public string SensorCode { get; set; } = string.Empty;
        public string? Location { get; set; }
    }

    public class BridgeInfoDto
    {
        public int BridgeId { get; set; }
        public string BridgeName { get; set; } = string.Empty;
        public string? Location { get; set; }
    }

    public class AcknowledgeRequest
    {
        public int AcknowledgedBy { get; set; }
    }

    public class BatchAcknowledgeRequest
    {
        public IEnumerable<int> AlarmIds { get; set; } = new List<int>();
        public int AcknowledgedBy { get; set; }
    }

    public class ResolveRequest
    {
        public string Resolution { get; set; } = string.Empty;
    }
}
