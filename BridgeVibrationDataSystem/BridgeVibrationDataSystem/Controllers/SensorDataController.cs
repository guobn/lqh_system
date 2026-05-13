using Microsoft.AspNetCore.Mvc;
using System.Entity.Models;
using System.IService;

namespace BridgeVibrationDataSystem.Controllers
{
    /// <summary>
    /// 传感器数据控制器
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class SensorDataController : ControllerBase
    {
        private readonly ISensorDataService _sensorDataService;

        public SensorDataController(ISensorDataService sensorDataService)
        {
            _sensorDataService = sensorDataService;
        }

        /// <summary>
        /// 获取实时数据
        /// </summary>
        [HttpGet("realtime")]
        public async Task<IActionResult> GetRealtime([FromQuery] int? bridgeId = null)
        {
            var data = await _sensorDataService.GetRealtimeDataAsync(bridgeId);
            return Ok(new { success = true, data });
        }

        /// <summary>
        /// 获取指定传感器的最新数据
        /// </summary>
        [HttpGet("latest/{sensorId}")]
        public async Task<IActionResult> GetLatest(int sensorId)
        {
            var data = await _sensorDataService.GetLatestDataAsync(sensorId);
            if (data == null)
                return NotFound(new { success = false, message = "暂无数据" });

            return Ok(new { success = true, data });
        }

        /// <summary>
        /// 获取指定传感器的最新N条数据
        /// </summary>
        [HttpGet("latest/{sensorId}/count/{count}")]
        public async Task<IActionResult> GetLatestN(int sensorId, int count)
        {
            var data = await _sensorDataService.GetLatestNDataAsync(sensorId, count);
            return Ok(new { success = true, data });
        }

        /// <summary>
        /// 获取历史数据
        /// </summary>
        [HttpGet("history/{sensorId}")]
        public async Task<IActionResult> GetHistory(
            int sensorId,
            [FromQuery] DateTime startTime,
            [FromQuery] DateTime endTime)
        {
            if (startTime >= endTime)
                return BadRequest(new { success = false, message = "开始时间必须小于结束时间" });

            var data = await _sensorDataService.GetHistoryDataAsync(sensorId, startTime, endTime);
            return Ok(new { success = true, data });
        }

        /// <summary>
        /// 获取指定桥梁的所有传感器最新数据
        /// </summary>
        [HttpGet("bridge/{bridgeId}")]
        public async Task<IActionResult> GetByBridge(int bridgeId)
        {
            var data = await _sensorDataService.GetLatestDataByBridgeAsync(bridgeId);
            return Ok(new { success = true, data });
        }

        /// <summary>
        /// 保存传感器数据（用于测试）
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Save([FromBody] SensorData data)
        {
            try
            {
                var saved = await _sensorDataService.SaveSensorDataAsync(data);
                return Ok(new { success = true, data = saved });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// 批量保存传感器数据
        /// </summary>
        [HttpPost("bulk")]
        public async Task<IActionResult> BulkSave([FromBody] List<SensorData> dataList)
        {
            try
            {
                await _sensorDataService.BulkSaveSensorDataAsync(dataList);
                return Ok(new { success = true, message = $"成功保存{dataList.Count}条数据" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
    }
}
