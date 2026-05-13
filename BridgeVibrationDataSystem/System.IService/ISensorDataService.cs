using System.Entity.Models;

namespace System.IService
{
    /// <summary>
    /// 传感器数据服务接口
    /// </summary>
    public interface ISensorDataService
    {
        /// <summary>
        /// 保存传感器数据
        /// </summary>
        Task<SensorData> SaveSensorDataAsync(SensorData data);

        /// <summary>
        /// 批量保存传感器数据
        /// </summary>
        Task BulkSaveSensorDataAsync(IEnumerable<SensorData> dataList);

        /// <summary>
        /// 获取指定传感器的最新数据
        /// </summary>
        Task<SensorData?> GetLatestDataAsync(int sensorId);

        /// <summary>
        /// 批量获取多个传感器的最新数据
        /// </summary>
        Task<Dictionary<int, SensorData>> GetLatestDataMapAsync(IEnumerable<int> sensorIds);

        /// <summary>
        /// 获取指定传感器的历史数据
        /// </summary>
        Task<IEnumerable<SensorData>> GetHistoryDataAsync(int sensorId, DateTime startTime, DateTime endTime);

        /// <summary>
        /// 获取指定传感器的最新N条数据
        /// </summary>
        Task<IEnumerable<SensorData>> GetLatestNDataAsync(int sensorId, int count);

        /// <summary>
        /// 获取指定桥梁的所有传感器最新数据
        /// </summary>
        Task<IEnumerable<SensorData>> GetLatestDataByBridgeAsync(int bridgeId);

        /// <summary>
        /// 获取实时数据（用于前端展示）
        /// </summary>
        Task<IEnumerable<RealtimeSensorData>> GetRealtimeDataAsync(int? bridgeId = null);

        /// <summary>
        /// 清理历史数据
        /// </summary>
        Task<int> CleanupOldDataAsync(DateTime beforeDate);
    }

    /// <summary>
    /// 实时传感器数据（前端展示用）
    /// </summary>
    public class RealtimeSensorData
    {
        public int SensorId { get; set; }
        public string SensorCode { get; set; } = string.Empty;
        public string SensorName { get; set; } = string.Empty;
        public string SensorType { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime RecordTime { get; set; }
        public int? BridgeId { get; set; }
        public decimal? ValueFloat1 { get; set; }
        public decimal? ValueFloat2 { get; set; }
        public decimal? ValueFloat3 { get; set; }
        public decimal? ValueFloat4 { get; set; }
        public int? ValueInt1 { get; set; }
        public decimal? Threshold { get; set; }
        public string? Unit { get; set; }
    }
}
