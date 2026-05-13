using System.Text.Json.Serialization;

namespace BridgeVibrationDataSystem.Models.SensorData
{
    /// <summary>
    /// 温度传感器数据
    /// </summary>
    public class TemperatureSensorData : SensorDataBase
    {
        /// <summary>
        /// 温度值（单位：°C）
        /// </summary>
        [JsonPropertyName("temperature")]
        public double Temperature { get; set; }

        public override string ToString()
        {
            return $"{base.ToString()} | Temperature: {Temperature:F2}°C";
        }
    }
}
