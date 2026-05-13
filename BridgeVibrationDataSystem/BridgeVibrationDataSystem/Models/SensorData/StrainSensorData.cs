using System.Text.Json.Serialization;

namespace BridgeVibrationDataSystem.Models.SensorData
{
    /// <summary>
    /// 应变传感器数据
    /// </summary>
    public class StrainSensorData : SensorDataBase
    {
        /// <summary>
        /// 应变值（单位：µε）
        /// </summary>
        [JsonPropertyName("strain")]
        public double Strain { get; set; }

        public override string ToString()
        {
            return $"{base.ToString()} | Strain: {Strain:F2}µε";
        }
    }
}
