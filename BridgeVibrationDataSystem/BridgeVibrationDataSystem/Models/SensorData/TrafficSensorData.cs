using System.Text.Json.Serialization;

namespace BridgeVibrationDataSystem.Models.SensorData
{
    /// <summary>
    /// 交通传感器数据
    /// </summary>
    public class TrafficSensorData : SensorDataBase
    {
        /// <summary>
        /// 车辆数量
        /// </summary>
        [JsonPropertyName("vehicleCount")]
        public int VehicleCount { get; set; }

        /// <summary>
        /// 平均速度（单位：km/h）
        /// </summary>
        [JsonPropertyName("averageSpeed")]
        public double AverageSpeed { get; set; }

        /// <summary>
        /// 交通强度（0-10）
        /// </summary>
        [JsonPropertyName("trafficIntensity")]
        public int TrafficIntensity { get; set; }

        public override string ToString()
        {
            return $"{base.ToString()} | VehicleCount: {VehicleCount} | AvgSpeed: {AverageSpeed:F2}km/h | Intensity: {TrafficIntensity}";
        }
    }
}
