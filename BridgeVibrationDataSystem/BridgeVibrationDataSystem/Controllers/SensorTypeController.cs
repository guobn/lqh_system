using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Entity.Models;
using System.IService;
using System.Security.Claims;

namespace BridgeVibrationDataSystem.Controllers
{
    /// <summary>
    /// 传感器类型管理控制器
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]  // 需要登录
    public class SensorTypeController : ControllerBase
    {
        private readonly ISensorTypeService _sensorTypeService;

        public SensorTypeController(ISensorTypeService sensorTypeService)
        {
            _sensorTypeService = sensorTypeService;
        }

        /// <summary>
        /// 获取所有传感器类型
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var types = await _sensorTypeService.GetAllSensorTypesAsync();
            return Ok(new { success = true, data = types });
        }

        /// <summary>
        /// 根据ID获取传感器类型
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var type = await _sensorTypeService.GetSensorTypeByIdAsync(id);
            if (type == null)
                return NotFound(new { success = false, message = "传感器类型不存在" });

            return Ok(new { success = true, data = type });
        }

        /// <summary>
        /// 创建传感器类型（仅管理员）
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Administrator,SystemAdmin,系统管理员")]
        public async Task<IActionResult> Create([FromBody] SensorType sensorType)
        {
            try
            {
                // 检查用户权限
                if (!IsAdmin())
                {
                    return Forbid();
                }

                var created = await _sensorTypeService.CreateSensorTypeAsync(sensorType);
                return CreatedAtAction(nameof(GetById), new { id = created.SensorTypeId },
                    new { success = true, data = created });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// 更新传感器类型（仅管理员）
        /// </summary>
        [HttpPut("{id}")]
        [Authorize(Roles = "Administrator,SystemAdmin,系统管理员")]
        public async Task<IActionResult> Update(int id, [FromBody] SensorType sensorType)
        {
            // 检查用户权限
            if (!IsAdmin())
            {
                return Forbid();
            }

            if (id != sensorType.SensorTypeId)
                return BadRequest(new { success = false, message = "ID不匹配" });

            var result = await _sensorTypeService.UpdateSensorTypeAsync(sensorType);
            if (!result)
                return NotFound(new { success = false, message = "传感器类型不存在" });

            return Ok(new { success = true, message = "更新成功" });
        }

        /// <summary>
        /// 删除传感器类型（仅管理员）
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

            var result = await _sensorTypeService.DeleteSensorTypeAsync(id);
            if (!result)
                return NotFound(new { success = false, message = "传感器类型不存在" });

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
}
