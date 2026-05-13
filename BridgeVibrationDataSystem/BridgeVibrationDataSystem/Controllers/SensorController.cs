using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Entity.Models;
using System.IService;
using System.Security.Claims;

namespace BridgeVibrationDataSystem.Controllers
{
    /// <summary>
    /// 传感器管理控制器
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]  // 需要登录
    public class SensorController : ControllerBase
    {
        private readonly ISensorService _sensorService;

        public SensorController(ISensorService sensorService)
        {
            _sensorService = sensorService;
        }

        /// <summary>
        /// 获取所有传感器
        /// </summary>
        [HttpGet]
        [AllowAnonymous]  // 允许匿名访问，供模拟器使用
        public async Task<IActionResult> GetAll([FromQuery] int? bridgeId = null)
        {
            try
            {
                IEnumerable<Sensor> sensors;
                if (bridgeId.HasValue)
                {
                    sensors = await _sensorService.GetSensorsByBridgeIdAsync(bridgeId.Value);
                }
                else
                {
                    sensors = await _sensorService.GetAllSensorsAsync();
                }
                
                // 转换为DTO避免循环引用
                var sensorDtos = sensors.Select(s => new SensorDto
                {
                    SensorId = s.SensorId,
                    SensorCode = s.SensorCode,
                    BridgeId = s.BridgeId,
                    SensorType = s.SensorType != null ? new SensorTypeDto
                    {
                        SensorTypeId = s.SensorType.SensorTypeId,
                        TypeName = s.SensorType.TypeName,
                        Unit = s.SensorType.Unit,
                        Description = s.SensorType.Description
                    } : null,
                    Location = s.Location,
                    MinRange = s.MinRange,
                    MaxRange = s.MaxRange,
                    SampleRate = s.SampleRate,
                    Status = s.Status,
                    InstallationDate = s.InstallationDate
                });

                return Ok(new { success = true, data = sensorDtos });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"获取传感器列表失败: {ex.Message}" });
            }
        }

        /// <summary>
        /// 根据ID获取传感器
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var sensor = await _sensorService.GetSensorByIdAsync(id);
            if (sensor == null)
                return NotFound(new { success = false, message = "传感器不存在" });

            return Ok(new { success = true, data = sensor });
        }

        /// <summary>
        /// 根据编码获取传感器
        /// </summary>
        [HttpGet("code/{sensorCode}")]
        public async Task<IActionResult> GetByCode(string sensorCode)
        {
            var sensor = await _sensorService.GetSensorByCodeAsync(sensorCode);
            if (sensor == null)
                return NotFound(new { success = false, message = "传感器不存在" });

            return Ok(new { success = true, data = sensor });
        }

        /// <summary>
        /// 获取传感器树形结构
        /// </summary>
        [HttpGet("tree")]
        public async Task<IActionResult> GetTree([FromQuery] int? bridgeId = null)
        {
            var tree = await _sensorService.GetSensorTreeAsync(bridgeId);
            return Ok(new { success = true, data = tree });
        }

        /// <summary>
        /// 获取传感器统计
        /// </summary>
        [HttpGet("statistics")]
        public async Task<IActionResult> GetStatistics()
        {
            var statistics = await _sensorService.GetSensorStatisticsAsync();
            return Ok(new { success = true, data = statistics });
        }

        /// <summary>
        /// 创建传感器（仅管理员）
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Administrator,SystemAdmin,系统管理员")]
        public async Task<IActionResult> Create([FromBody] UpdateSensorRequest request)
        {
            try
            {
                // 检查用户权限
                if (!IsAdmin())
                {
                    return Forbid();
                }
                
                // 将DTO转换为实体
                var sensor = new Sensor
                {
                    SensorCode = request.SensorCode,
                    SensorTypeId = request.SensorTypeId,
                    BridgeId = request.BridgeId,
                    Location = request.Location,
                    MinRange = request.MinRange,
                    MaxRange = request.MaxRange,
                    SampleRate = request.SampleRate,
                    Status = request.Status,
                    Remarks = request.Remarks,
                    InstallationDate = request.InstallationDate
                };
                
                var created = await _sensorService.CreateSensorAsync(sensor);
                return CreatedAtAction(nameof(GetById), new { id = created.SensorId },
                    new { success = true, data = created });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// 更新传感器（仅管理员）
        /// </summary>
        [HttpPut("{id}")]
        [Authorize(Roles = "Administrator,SystemAdmin,系统管理员")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateSensorRequest request)
        {
            // 检查用户权限
            if (!IsAdmin())
            {
                return Forbid();
            }
            
            if (request.SensorId == null || id != request.SensorId)
                return BadRequest(new { success = false, message = "ID不匹配" });

            // 将DTO转换为实体
            var sensor = new Sensor
            {
                SensorId = request.SensorId.Value,
                SensorCode = request.SensorCode,
                SensorTypeId = request.SensorTypeId,
                BridgeId = request.BridgeId,
                Location = request.Location,
                MinRange = request.MinRange,
                MaxRange = request.MaxRange,
                SampleRate = request.SampleRate,
                Status = request.Status,
                Remarks = request.Remarks,
                InstallationDate = request.InstallationDate
            };

            var result = await _sensorService.UpdateSensorAsync(sensor);
            if (!result)
                return NotFound(new { success = false, message = "传感器不存在" });

            return Ok(new { success = true, message = "更新成功" });
        }

        /// <summary>
        /// 更新传感器状态（仅管理员）
        /// </summary>
        [HttpPut("{id}/status")]
        [Authorize(Roles = "Administrator,SystemAdmin,系统管理员")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateStatusRequest request)
        {
            // 检查用户权限
            if (!IsAdmin())
            {
                return Forbid();
            }
            
            var result = await _sensorService.UpdateSensorStatusAsync(id, request.Status);
            if (!result)
                return NotFound(new { success = false, message = "传感器不存在" });

            return Ok(new { success = true, message = "状态更新成功" });
        }

        /// <summary>
        /// 删除传感器（仅管理员）
        /// </summary>
        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrator,SystemAdmin,系统管理员")]
        public async Task<IActionResult> Delete(int id)
        {
            // 检查用户权限
            if (!IsAdmin())
            {
                return Forbid();
            }
            
            var result = await _sensorService.DeleteSensorAsync(id);
            if (!result)
                return NotFound(new { success = false, message = "传感器不存在" });

            return Ok(new { success = true, message = "删除成功" });
        }
        
        /// <summary>
        /// 检查当前用户是否为管理员
        /// </summary>
        private bool IsAdmin()
        {
            var roles = User.FindAll(ClaimTypes.Role).Select(c => c.Value);
            return roles.Contains("Administrator") || roles.Contains("SystemAdmin") || roles.Contains("系统管理员");
        }
    }

    public class UpdateStatusRequest
    {
        public string Status { get; set; } = string.Empty;
    }
    
    /// <summary>
    /// 传感器DTO - 避免循环引用
    /// </summary>
    public class SensorDto
    {
        public int SensorId { get; set; }
        public string SensorCode { get; set; } = string.Empty;
        public int BridgeId { get; set; }
        public SensorTypeDto SensorType { get; set; } = null!;
        public string? Location { get; set; }
        public decimal? MinRange { get; set; }
        public decimal? MaxRange { get; set; }
        public int? SampleRate { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime? InstallationDate { get; set; }
    }
    
    /// <summary>
    /// 传感器类型DTO
    /// </summary>
    public class SensorTypeDto
    {
        public int SensorTypeId { get; set; }
        public string TypeName { get; set; } = string.Empty;
        public string? Unit { get; set; }
        public string? Description { get; set; }
    }
    
    /// <summary>
    /// 传感器更新请求DTO
    /// </summary>
    public class UpdateSensorRequest
    {
        public int? SensorId { get; set; }
        public string SensorCode { get; set; } = string.Empty;
        public int SensorTypeId { get; set; }
        public int BridgeId { get; set; }
        public string? Location { get; set; }
        public decimal? MinRange { get; set; }
        public decimal? MaxRange { get; set; }
        public int? SampleRate { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? Remarks { get; set; }
        public DateTime? InstallationDate { get; set; }
    }
}
