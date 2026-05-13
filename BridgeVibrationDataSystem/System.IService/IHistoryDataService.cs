using System.Entity.Models;

namespace System.IService
{
    /// <summary>
    /// 历史数据查询服务接口
    /// </summary>
    public interface IHistoryDataService
    {
        /// <summary>
        /// 分页查询历史数据
        /// </summary>
        Task<PagedResult<SensorData>> GetPagedHistoryDataAsync(HistoryDataQuery query);

        /// <summary>
        /// 获取数据聚合统计（按小时/天/周/月）
        /// </summary>
        Task<IEnumerable<DataAggregation>> GetAggregatedDataAsync(int sensorId, DateTime startTime, DateTime endTime, AggregationInterval interval);

        /// <summary>
        /// 导出历史数据为CSV
        /// </summary>
        Task<byte[]> ExportToCsvAsync(HistoryDataQuery query);

        /// <summary>
        /// 导出历史数据为Excel
        /// </summary>
        Task<byte[]> ExportToExcelAsync(HistoryDataQuery query);

        /// <summary>
        /// 获取传感器数据统计信息（最大值、最小值、平均值等）
        /// </summary>
        Task<SensorStatisticsDetail> GetSensorStatisticsAsync(int sensorId, DateTime startTime, DateTime endTime);

        /// <summary>
        /// 获取多个传感器的数据对比
        /// </summary>
        Task<IEnumerable<SensorComparisonData>> GetSensorComparisonAsync(IEnumerable<int> sensorIds, DateTime startTime, DateTime endTime);
    }

    /// <summary>
    /// 历史数据查询参数
    /// </summary>
    public class HistoryDataQuery
    {
        public int? SensorId { get; set; }
        public int? BridgeId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 50;
        public string? SortBy { get; set; } = "RecordTime";
        public bool SortDescending { get; set; } = true;
    }

    /// <summary>
    /// 分页结果
    /// </summary>
    public class PagedResult<T>
    {
        public List<T> Items { get; set; } = new();
        public int TotalCount { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
        public bool HasPreviousPage => PageIndex > 1;
        public bool HasNextPage => PageIndex < TotalPages;
    }

    /// <summary>
    /// 数据聚合粒度
    /// </summary>
    public enum AggregationInterval
    {
        Hour,
        Day,
        Week,
        Month
    }

    /// <summary>
    /// 数据聚合结果
    /// </summary>
    public class DataAggregation
    {
        public DateTime Timestamp { get; set; }
        public decimal? MaxValue { get; set; }
        public decimal? MinValue { get; set; }
        public decimal? AvgValue { get; set; }
        public int Count { get; set; }
    }

    /// <summary>
    /// 传感器统计详情
    /// </summary>
    public class SensorStatisticsDetail
    {
        public int SensorId { get; set; }
        public string SensorCode { get; set; } = string.Empty;
        public string SensorName { get; set; } = string.Empty;
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public decimal? MaxValue { get; set; }
        public DateTime? MaxValueTime { get; set; }
        public decimal? MinValue { get; set; }
        public DateTime? MinValueTime { get; set; }
        public decimal? AvgValue { get; set; }
        public decimal? StdDev { get; set; }
        public int TotalCount { get; set; }
        public int AlarmCount { get; set; }
    }

    /// <summary>
    /// 传感器对比数据
    /// </summary>
    public class SensorComparisonData
    {
        public int SensorId { get; set; }
        public string SensorCode { get; set; } = string.Empty;
        public string SensorName { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public decimal? MaxValue { get; set; }
        public decimal? MinValue { get; set; }
        public decimal? AvgValue { get; set; }
        public int AlarmCount { get; set; }
    }
}
