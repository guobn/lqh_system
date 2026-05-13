using Microsoft.AspNetCore.Mvc;
using System.IService;

namespace BridgeVibrationDataSystem.Controllers
{
    /// <summary>
    /// 历史数据查询控制器
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class HistoryDataController : ControllerBase
    {
        private readonly IHistoryDataService _historyDataService;

        public HistoryDataController(IHistoryDataService historyDataService)
        {
            _historyDataService = historyDataService;
        }

        /// <summary>
        /// 分页查询历史数据
        /// </summary>
        [HttpGet("paged")]
        public async Task<IActionResult> GetPagedHistory(
            [FromQuery] int? sensorId,
            [FromQuery] int? bridgeId,
            [FromQuery] DateTime startTime,
            [FromQuery] DateTime endTime,
            [FromQuery] int pageIndex = 1,
            [FromQuery] int pageSize = 50,
            [FromQuery] string? sortBy = "RecordTime",
            [FromQuery] bool sortDescending = true)
        {
            var query = new HistoryDataQuery
            {
                SensorId = sensorId,
                BridgeId = bridgeId,
                StartTime = startTime,
                EndTime = endTime,
                PageIndex = pageIndex,
                PageSize = pageSize,
                SortBy = sortBy,
                SortDescending = sortDescending
            };

            var result = await _historyDataService.GetPagedHistoryDataAsync(query);

            return Ok(new
            {
                success = true,
                data = result.Items.Select(d => new
                {
                    dataId = d.DataId,
                    sensorId = d.SensorId,
                    sensorCode = d.Sensor?.SensorCode,
                    sensorType = d.Sensor?.SensorType?.TypeName,
                    recordTime = d.RecordTime,
                    valueFloat1 = d.ValueFloat1,
                    valueFloat2 = d.ValueFloat2,
                    valueFloat3 = d.ValueFloat3,
                    valueFloat4 = d.ValueFloat4,
                    valueInt1 = d.ValueInt1,
                    status = d.Status
                }),
                pagination = new
                {
                    totalCount = result.TotalCount,
                    pageIndex = result.PageIndex,
                    pageSize = result.PageSize,
                    totalPages = result.TotalPages,
                    hasPreviousPage = result.HasPreviousPage,
                    hasNextPage = result.HasNextPage
                }
            });
        }

        /// <summary>
        /// 获取数据聚合统计
        /// </summary>
        [HttpGet("aggregation/{sensorId}")]
        public async Task<IActionResult> GetAggregation(
            int sensorId,
            [FromQuery] DateTime startTime,
            [FromQuery] DateTime endTime,
            [FromQuery] AggregationInterval interval = AggregationInterval.Hour)
        {
            var result = await _historyDataService.GetAggregatedDataAsync(sensorId, startTime, endTime, interval);

            return Ok(new
            {
                success = true,
                data = result.Select(a => new
                {
                    timestamp = a.Timestamp,
                    maxValue = a.MaxValue,
                    minValue = a.MinValue,
                    avgValue = a.AvgValue,
                    count = a.Count
                })
            });
        }

        /// <summary>
        /// 获取传感器统计详情
        /// </summary>
        [HttpGet("statistics/{sensorId}")]
        public async Task<IActionResult> GetStatistics(
            int sensorId,
            [FromQuery] DateTime startTime,
            [FromQuery] DateTime endTime)
        {
            var result = await _historyDataService.GetSensorStatisticsAsync(sensorId, startTime, endTime);

            return Ok(new
            {
                success = true,
                data = new
                {
                    sensorId = result.SensorId,
                    sensorCode = result.SensorCode,
                    sensorName = result.SensorName,
                    startTime = result.StartTime,
                    endTime = result.EndTime,
                    maxValue = result.MaxValue,
                    maxValueTime = result.MaxValueTime,
                    minValue = result.MinValue,
                    minValueTime = result.MinValueTime,
                    avgValue = result.AvgValue,
                    stdDev = result.StdDev,
                    totalCount = result.TotalCount,
                    alarmCount = result.AlarmCount
                }
            });
        }

        /// <summary>
        /// 获取传感器数据对比
        /// </summary>
        [HttpGet("comparison")]
        public async Task<IActionResult> GetComparison(
            [FromQuery] string sensorIds, // 逗号分隔的传感器ID列表
            [FromQuery] DateTime startTime,
            [FromQuery] DateTime endTime)
        {
            var ids = sensorIds.Split(',').Select(int.Parse).ToList();
            var result = await _historyDataService.GetSensorComparisonAsync(ids, startTime, endTime);

            return Ok(new
            {
                success = true,
                data = result.Select(r => new
                {
                    sensorId = r.SensorId,
                    sensorCode = r.SensorCode,
                    sensorName = r.SensorName,
                    location = r.Location,
                    maxValue = r.MaxValue,
                    minValue = r.MinValue,
                    avgValue = r.AvgValue,
                    alarmCount = r.AlarmCount
                })
            });
        }

        /// <summary>
        /// 导出历史数据为CSV
        /// </summary>
        [HttpGet("export/csv")]
        public async Task<IActionResult> ExportCsv(
            [FromQuery] int? sensorId,
            [FromQuery] int? bridgeId,
            [FromQuery] DateTime startTime,
            [FromQuery] DateTime endTime)
        {
            var query = new HistoryDataQuery
            {
                SensorId = sensorId,
                BridgeId = bridgeId,
                StartTime = startTime,
                EndTime = endTime
            };

            var csvBytes = await _historyDataService.ExportToCsvAsync(query);

            return File(csvBytes, "text/csv", $"sensor_data_{DateTime.Now:yyyyMMddHHmmss}.csv");
        }

        /// <summary>
        /// 导出历史数据为Excel
        /// </summary>
        [HttpGet("export/excel")]
        public async Task<IActionResult> ExportExcel(
            [FromQuery] int? sensorId,
            [FromQuery] int? bridgeId,
            [FromQuery] DateTime startTime,
            [FromQuery] DateTime endTime)
        {
            var query = new HistoryDataQuery
            {
                SensorId = sensorId,
                BridgeId = bridgeId,
                StartTime = startTime,
                EndTime = endTime
            };

            var excelBytes = await _historyDataService.ExportToExcelAsync(query);

            return File(excelBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"sensor_data_{DateTime.Now:yyyyMMddHHmmss}.xlsx");
        }
    }
}
