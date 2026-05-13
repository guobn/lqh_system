using Microsoft.EntityFrameworkCore;
using System.Entity.Models;
using System.EntityFrameworkCore;
using System.IRepository;
using System.IService;
using System.Text;

namespace System.Service
{
    /// <summary>
    /// 历史数据查询服务实现
    /// </summary>
    public class HistoryDataService : IHistoryDataService
    {
        private readonly ISensorDataRepository _sensorDataRepository;
        private readonly ISensorRepository _sensorRepository;
        private readonly BridgeDbContext _context;

        public HistoryDataService(
            ISensorDataRepository sensorDataRepository,
            ISensorRepository sensorRepository,
            BridgeDbContext context)
        {
            _sensorDataRepository = sensorDataRepository;
            _sensorRepository = sensorRepository;
            _context = context;
        }

        public async Task<PagedResult<SensorData>> GetPagedHistoryDataAsync(HistoryDataQuery query)
        {
            var queryable = _context.Set<SensorData>().AsQueryable();

            // 应用筛选条件
            if (query.SensorId.HasValue)
            {
                queryable = queryable.Where(d => d.SensorId == query.SensorId.Value);
            }

            if (query.BridgeId.HasValue)
            {
                var sensorIds = await _context.Set<Sensor>()
                    .Where(s => s.BridgeId == query.BridgeId.Value)
                    .Select(s => s.SensorId)
                    .ToListAsync();
                queryable = queryable.Where(d => sensorIds.Contains(d.SensorId));
            }

            queryable = queryable.Where(d => d.RecordTime >= query.StartTime && d.RecordTime <= query.EndTime);

            // 计算总数
            var totalCount = await queryable.CountAsync();

            // 应用排序
            queryable = query.SortBy?.ToLower() switch
            {
                "recordtime" => query.SortDescending ? queryable.OrderByDescending(d => d.RecordTime) : queryable.OrderBy(d => d.RecordTime),
                "valuefloat1" => query.SortDescending ? queryable.OrderByDescending(d => d.ValueFloat1) : queryable.OrderBy(d => d.ValueFloat1),
                _ => queryable.OrderByDescending(d => d.RecordTime)
            };

            // 应用分页
            var items = await queryable
                .Skip((query.PageIndex - 1) * query.PageSize)
                .Take(query.PageSize)
                .Include(d => d.Sensor)
                .ThenInclude(s => s!.SensorType)
                .ToListAsync();

            return new PagedResult<SensorData>
            {
                Items = items,
                TotalCount = totalCount,
                PageIndex = query.PageIndex,
                PageSize = query.PageSize
            };
        }

        public async Task<IEnumerable<DataAggregation>> GetAggregatedDataAsync(
            int sensorId, DateTime startTime, DateTime endTime, AggregationInterval interval)
        {
            var data = await _sensorDataRepository.GetDataByTimeRangeAsync(sensorId, startTime, endTime);

            // 根据时间间隔分组
            var grouped = interval switch
            {
                AggregationInterval.Hour => data.GroupBy(d => new DateTime(d.RecordTime.Year, d.RecordTime.Month, d.RecordTime.Day, d.RecordTime.Hour, 0, 0)),
                AggregationInterval.Day => data.GroupBy(d => d.RecordTime.Date),
                AggregationInterval.Week => data.GroupBy(d => d.RecordTime.AddDays(-(int)d.RecordTime.DayOfWeek).Date),
                AggregationInterval.Month => data.GroupBy(d => new DateTime(d.RecordTime.Year, d.RecordTime.Month, 1)),
                _ => data.GroupBy(d => d.RecordTime.Date)
            };

            return grouped.Select(g => new DataAggregation
            {
                Timestamp = g.Key,
                MaxValue = g.Max(d => d.ValueFloat1),
                MinValue = g.Min(d => d.ValueFloat1),
                AvgValue = (decimal?)g.Average(d => (double?)d.ValueFloat1),
                Count = g.Count()
            }).OrderBy(a => a.Timestamp);
        }

        public async Task<byte[]> ExportToCsvAsync(HistoryDataQuery query)
        {
            // 获取所有数据（不分页）
            query.PageIndex = 1;
            query.PageSize = int.MaxValue;
            var result = await GetPagedHistoryDataAsync(query);

            var csv = new StringBuilder();
            csv.AppendLine("时间戳,传感器ID,传感器名称,数值1,数值2,数值3,数值4,整数值,状态");

            foreach (var item in result.Items)
            {
                csv.AppendLine($"{item.RecordTime:yyyy-MM-dd HH:mm:ss},{item.SensorId},{item.Sensor?.SensorCode},{item.ValueFloat1},{item.ValueFloat2},{item.ValueFloat3},{item.ValueFloat4},{item.ValueInt1},{item.Status}");
            }

            return Encoding.UTF8.GetBytes(csv.ToString());
        }

        public async Task<byte[]> ExportToExcelAsync(HistoryDataQuery query)
        {
            // 简化版本，返回CSV格式（实际项目中可以使用EPPlus等库生成真正的Excel文件）
            return await ExportToCsvAsync(query);
        }

        public async Task<SensorStatisticsDetail> GetSensorStatisticsAsync(int sensorId, DateTime startTime, DateTime endTime)
        {
            var sensor = await _sensorRepository.GetSensorWithTypeAsync(sensorId);
            var data = await _sensorDataRepository.GetDataByTimeRangeAsync(sensorId, startTime, endTime);
            var dataList = data.ToList();

            if (dataList.Count == 0)
            {
                return new SensorStatisticsDetail
                {
                    SensorId = sensorId,
                    SensorCode = sensor?.SensorCode ?? "Unknown",
                    SensorName = $"{sensor?.SensorType?.TypeName ?? "传感器"}-{sensor?.SensorCode}",
                    StartTime = startTime,
                    EndTime = endTime,
                    TotalCount = 0
                };
            }

            var values = dataList.Select(d => d.ValueFloat1).Where(v => v.HasValue).Select(v => v!.Value).ToList();
            var maxValue = values.Max();
            var minValue = values.Min();
            var avgValue = values.Average();

            var maxData = dataList.FirstOrDefault(d => d.ValueFloat1 == maxValue);
            var minData = dataList.FirstOrDefault(d => d.ValueFloat1 == minValue);

            // 计算标准差
            var variance = values.Select(v => (double)((v - avgValue) * (v - avgValue))).Average();
            var stdDev = (decimal?)Math.Sqrt(variance);

            // 统计报警次数（超过阈值的次数）
            var alarmCount = dataList.Count(d => d.Status != "NORMAL");

            return new SensorStatisticsDetail
            {
                SensorId = sensorId,
                SensorCode = sensor?.SensorCode ?? "Unknown",
                SensorName = $"{sensor?.SensorType?.TypeName ?? "传感器"}-{sensor?.SensorCode}",
                StartTime = startTime,
                EndTime = endTime,
                MaxValue = maxValue,
                MaxValueTime = maxData?.RecordTime,
                MinValue = minValue,
                MinValueTime = minData?.RecordTime,
                AvgValue = avgValue,
                StdDev = stdDev,
                TotalCount = dataList.Count,
                AlarmCount = alarmCount
            };
        }

        public async Task<IEnumerable<SensorComparisonData>> GetSensorComparisonAsync(
            IEnumerable<int> sensorIds, DateTime startTime, DateTime endTime)
        {
            var result = new List<SensorComparisonData>();

            foreach (var sensorId in sensorIds)
            {
                var stats = await GetSensorStatisticsAsync(sensorId, startTime, endTime);
                result.Add(new SensorComparisonData
                {
                    SensorId = sensorId,
                    SensorCode = stats.SensorCode,
                    SensorName = stats.SensorName,
                    Location = "", // 可以从sensor获取
                    MaxValue = stats.MaxValue,
                    MinValue = stats.MinValue,
                    AvgValue = stats.AvgValue,
                    AlarmCount = stats.AlarmCount
                });
            }

            return result;
        }
    }
}
