using System.Text.Json.Serialization;

namespace BridgeVibrationDataSystem.Models.SensorData
{
    /// <summary>
    /// 压力传感器数据
    /// </summary>
    public class PressureSensorData : SensorDataBase
    {
        /// <summary>
        /// 压力值（单位：hPa）
        /// </summary>
        [JsonPropertyName("pressure")]
        public double Pressure { get; set; }

        public override string ToString()
        {
            return $"{base.ToString()} | Pressure: {Pressure:F2}hPa";
        }
    }
}
