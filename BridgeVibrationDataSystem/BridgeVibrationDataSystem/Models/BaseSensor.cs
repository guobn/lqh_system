using System.Text.Json.Serialization;

namespace Cms.WebApi.Models
{
    public class BaseSensor
    {
        /// <summary>
        /// 请求类型
        /// </summary>
        [JsonPropertyName("action")]
        public string Action { get; set; } = string.Empty;
        /// <summary>
        /// 传感器id作为标识
        /// </summary>
        [JsonPropertyName("sensorId")]
        public string SensorId { get; set; } = string.Empty;
        /// <summary>
        /// 传感器名字
        /// </summary>
        [JsonPropertyName("sensorName")]
        public string SensorName { get; set; } = string.Empty;
        /// <summary>
        /// 数据发送的时间
        /// </summary>
        [JsonPropertyName("formattedTime")]
        public string FormattedTime { get; set; } = string.Empty;
        /// <summary>
        /// 传感器状态
        /// </summary>
        [JsonPropertyName("status")]
        public SensorStatus Status { get; set; } = SensorStatus.NORMAL;

    }
}
