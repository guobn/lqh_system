using System.Text.Json.Serialization;

namespace BridgeVibrationDataSystem.Models.SensorData
{
    /// <summary>
    /// 湿度传感器数据
    /// </summary>
    public class HumiditySensorData : SensorDataBase
    {
        /// <summary>
        /// 湿度值（单位：%RH）
        /// </summary>
        [JsonPropertyName("humidity")]
        public double Humidity { get; set; }

        public override string ToString()
        {
            return $"{base.ToString()} | Humidity: {Humidity:F2}%RH";
        }
    }
}
