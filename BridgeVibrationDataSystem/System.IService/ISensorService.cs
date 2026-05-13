using System.Entity.Models;

namespace System.IService
{
    /// <summary>
    /// 传感器服务接口
    /// </summary>
    public interface ISensorService
    {
        /// <summary>
        /// 获取所有传感器
        /// </summary>
        Task<IEnumerable<Sensor>> GetAllSensorsAsync();

        /// <summary>
        /// 根据ID获取传感器
        /// </summary>
        Task<Sensor?> GetSensorByIdAsync(int id);

        /// <summary>
        /// 获取指定桥梁的传感器
        /// </summary>
        Task<IEnumerable<Sensor>> GetSensorsByBridgeIdAsync(int bridgeId);

        /// <summary>
        /// 根据传感器编码获取
        /// </summary>
        Task<Sensor?> GetSensorByCodeAsync(string sensorCode);

        /// <summary>
        /// 根据传感器编码批量获取
        /// </summary>
        Task<Dictionary<string, Sensor>> GetSensorsByCodesAsync(IEnumerable<string> sensorCodes);

        /// <summary>
        /// 创建传感器
        /// </summary>
        Task<Sensor> CreateSensorAsync(Sensor sensor);

        /// <summary>
        /// 更新传感器
        /// </summary>
        Task<bool> UpdateSensorAsync(Sensor sensor);

        /// <summary>
        /// 删除传感器
        /// </summary>
        Task<bool> DeleteSensorAsync(int id);

        /// <summary>
        /// 更新传感器状态
        /// </summary>
        Task<bool> UpdateSensorStatusAsync(int sensorId, string status);

        /// <summary>
        /// 获取传感器统计
        /// </summary>
        Task<SensorStatistics> GetSensorStatisticsAsync();

        /// <summary>
        /// 获取传感器树形结构
        /// </summary>
        Task<IEnumerable<SensorTreeNode>> GetSensorTreeAsync(int? bridgeId = null);
    }

    /// <summary>
    /// 传感器统计
    /// </summary>
    public class SensorStatistics
    {
        public int Total { get; set; }
        public int Online { get; set; }
        public int Offline { get; set; }
        public int Fault { get; set; }
        public int Active { get; set; }
    }

    /// <summary>
    /// 传感器树节点
    /// </summary>
    public class SensorTreeNode
    {
        public int SensorId { get; set; }
        public string SensorCode { get; set; } = string.Empty;
        public string SensorName { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string SensorType { get; set; } = string.Empty;
        public decimal? CurrentValue { get; set; }
        public decimal? Threshold { get; set; }
        public List<SensorTreeNode> Children { get; set; } = new();
    }
}
