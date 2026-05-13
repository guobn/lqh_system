using System.Text.Json.Serialization;

namespace BridgeVibrationDataSystem.Models.SensorData
{
    /// <summary>
    /// 降雨量传感器数据
    /// </summary>
    public class RainfallSensorData : SensorDataBase
    {
        /// <summary>
        /// 降雨量（单位：mm/h）
        /// </summary>
        [JsonPropertyName("rainfall")]
        public double Rainfall { get; set; }

        public override string ToString()
        {
            return $"{base.ToString()} | Rainfall: {Rainfall:F2}mm/h";
        }
    }
}
