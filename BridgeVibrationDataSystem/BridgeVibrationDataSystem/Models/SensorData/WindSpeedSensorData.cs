using System.Text.Json.Serialization;

namespace BridgeVibrationDataSystem.Models.SensorData
{
    /// <summary>
    /// 风速风向传感器数据
    /// </summary>
    public class WindSpeedSensorData : SensorDataBase
    {
        /// <summary>
        /// 风速（单位：m/s）
        /// </summary>
        [JsonPropertyName("windSpeed")]
        public double WindSpeed { get; set; }

        /// <summary>
        /// 风向（单位：度，0-360）
        /// </summary>
        [JsonPropertyName("windDirection")]
        public double WindDirection { get; set; }

        public override string ToString()
        {
            return $"{base.ToString()} | WindSpeed: {WindSpeed:F2}m/s | WindDirection: {WindDirection:F2}°";
        }
    }
}
