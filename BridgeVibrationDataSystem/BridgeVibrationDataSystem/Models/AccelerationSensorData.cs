using System;
using System.Text.Json.Serialization;

namespace Cms.WebApi.Models
{
    /// <summary>
    /// 加速度传感器
    /// </summary>
    public class AccelerationSensorData: BaseSensor
    {
        [JsonPropertyName("timestamp")]
        public long Timestamp { get; set; }

        [JsonPropertyName("accX")]
        public double AccX { get; set; }

        [JsonPropertyName("accY")]
        public double AccY { get; set; }

        [JsonPropertyName("accZ")]
        public double AccZ { get; set; }

        [JsonPropertyName("temperature")]
        public double Temperature { get; set; }

    }
    
}
