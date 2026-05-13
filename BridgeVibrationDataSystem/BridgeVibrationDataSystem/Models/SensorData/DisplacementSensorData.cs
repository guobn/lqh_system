using System.Text.Json.Serialization;

namespace BridgeVibrationDataSystem.Models.SensorData
{
    /// <summary>
    /// 位移传感器数据
    /// </summary>
    public class DisplacementSensorData : SensorDataBase
    {
        /// <summary>
        /// 位移值（单位：mm）
        /// </summary>
        [JsonPropertyName("displacement")]
        public double Displacement { get; set; }

        public override string ToString()
        {
            return $"{base.ToString()} | Displacement: {Displacement:F4}mm";
        }
    }
}
