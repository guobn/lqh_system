using BridgeVibrationDataSystem.Models.SensorData;
using System.IService;

namespace BridgeVibrationDataSystem.Services
{
    public interface ISensorMonitoringService
    {
        Task<SensorMonitoringBatchResult> ProcessBatchAsync(
            IReadOnlyList<SensorDataBase> sensorDataList,
            DateTime receivedAt,
            string sourceClientId,
            string? sourceInstanceName);
    }

    public class SensorMonitoringBatchResult
    {
        public int ReceivedCount { get; set; }
        public int MatchedSensorCount { get; set; }
        public int PersistedSensorDataCount { get; set; }
        public int GeneratedAlarmCount { get; set; }
        public List<RealtimeSensorData> RealtimeData { get; set; } = new();
        public List<string> Warnings { get; set; } = new();
    }
}
