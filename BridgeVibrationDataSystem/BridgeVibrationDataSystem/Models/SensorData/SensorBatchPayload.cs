using System.Text.Json.Serialization;

namespace BridgeVibrationDataSystem.Models.SensorData
{
    public class SensorBatchPayload
    {
        [JsonPropertyName("sourceClientId")]
        public string? SourceClientId { get; set; }

        [JsonPropertyName("instanceName")]
        public string? InstanceName { get; set; }

        [JsonPropertyName("sentAt")]
        public DateTime? SentAt { get; set; }

        [JsonPropertyName("data")]
        public List<SensorDataBase> Data { get; set; } = new();
    }
}
