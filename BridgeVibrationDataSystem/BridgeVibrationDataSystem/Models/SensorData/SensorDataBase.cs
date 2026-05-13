using System.Text.Json.Serialization;

namespace BridgeVibrationDataSystem.Models.SensorData
{
    /// <summary>
    /// 传感器数据基类
    /// </summary>
    public abstract class SensorDataBase
    {
        /// <summary>
        /// 传感器ID
        /// </summary>
        [JsonPropertyName("sensorId")]
        public string SensorId { get; set; } = string.Empty;

        /// <summary>
        /// 传感器类型
        /// </summary>
        [JsonPropertyName("sensorType")]
        public string SensorType { get; set; } = string.Empty;

        /// <summary>
        /// 数据采集时间戳
        /// </summary>
        [JsonPropertyName("timestamp")]
        public DateTime Timestamp { get; set; }

        /// <summary>
        /// 传感器状态
        /// </summary>
        [JsonPropertyName("sensorStatus")]
        public string SensorStatus { get; set; } = "NORMAL";

        public override string ToString()
        {
            return $"[{Timestamp:yyyy-MM-dd HH:mm:ss.fff}] {SensorType} | {SensorId} | Status: {SensorStatus}";
        }
    }
}
