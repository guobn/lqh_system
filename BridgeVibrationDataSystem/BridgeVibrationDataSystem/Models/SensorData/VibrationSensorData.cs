using System.Text.Json.Serialization;

namespace BridgeVibrationDataSystem.Models.SensorData
{
    /// <summary>
    /// 振动传感器数据
    /// </summary>
    public class VibrationSensorData : SensorDataBase
    {
        /// <summary>
        /// X轴加速度值
        /// </summary>
        [JsonPropertyName("accelerationX")]
        public double AccelerationX { get; set; }

        /// <summary>
        /// Y轴加速度值
        /// </summary>
        [JsonPropertyName("accelerationY")]
        public double AccelerationY { get; set; }

        /// <summary>
        /// Z轴加速度值
        /// </summary>
        [JsonPropertyName("accelerationZ")]
        public double AccelerationZ { get; set; }

        /// <summary>
        /// 振动频率（单位：Hz）
        /// </summary>
        [JsonPropertyName("frequency")]
        public double Frequency { get; set; }

        /// <summary>
        /// 位移（单位：mm）
        /// </summary>
        [JsonPropertyName("displacement")]
        public double Displacement { get; set; }

        /// <summary>
        /// 应变值
        /// </summary>
        [JsonPropertyName("strain")]
        public double Strain { get; set; }

        public override string ToString()
        {
            return $"{base.ToString()} | Acc: ({AccelerationX:F6}, {AccelerationY:F6}, {AccelerationZ:F6}) | " +
                   $"Freq: {Frequency:F2}Hz | Disp: {Displacement:F4}mm | Strain: {Strain:F2}";
        }
    }
}
