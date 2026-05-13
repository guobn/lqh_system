using System.Entity.Models;

namespace System.IService
{
    public interface IBridgeService
    {
        Task<IEnumerable<Bridge>> GetAllBridgesAsync();

        Task<Bridge?> GetBridgeByIdAsync(int id);

        Task<Bridge?> GetBridgeWithSensorsAsync(int bridgeId);

        Task<Bridge> CreateBridgeAsync(Bridge bridge);

        Task<bool> UpdateBridgeAsync(Bridge bridge);

        Task<bool> DeleteBridgeAsync(int id);

        Task<BridgeStatistics> GetBridgeStatisticsAsync(int bridgeId);

        Task<IEnumerable<Bridge>> SearchBridgesAsync(string keyword);

        Task<BridgeOverviewDto> GetBridgeOverviewAsync(int bridgeId, IEnumerable<string> currentRoles);
    }

    public class BridgeStatistics
    {
        public int BridgeId { get; set; }
        public string BridgeName { get; set; } = string.Empty;
        public int TotalSensors { get; set; }
        public int OnlineSensors { get; set; }
        public int OfflineSensors { get; set; }
        public int FaultSensors { get; set; }
        public int TodayAlarms { get; set; }
        public int UnacknowledgedAlarms { get; set; }
        public decimal HealthIndex { get; set; }
    }

    public class BridgeOverviewDto
    {
        public BridgeOverviewBridgeInfoDto BridgeInfo { get; set; } = new();
        public BridgeOverviewSensorSummaryDto SensorSummary { get; set; } = new();
        public BridgeOverviewAlarmSummaryDto AlarmSummary { get; set; } = new();
        public BridgeOverviewTaskSummaryDto TaskSummary { get; set; } = new();
        public BridgeOverviewAnalysisMaintenanceDto AnalysisAndMaintenance { get; set; } = new();
        public IEnumerable<BridgeOverviewSensorItemDto> SensorList { get; set; } = Array.Empty<BridgeOverviewSensorItemDto>();
    }

    public class BridgeOverviewBridgeInfoDto
    {
        public int BridgeId { get; set; }
        public string BridgeName { get; set; } = string.Empty;
        public string? Location { get; set; }
        public string? BridgeType { get; set; }
        public int? ConstructionYear { get; set; }
        public decimal Length { get; set; }
        public decimal Width { get; set; }
        public string? Description { get; set; }
    }

    public class BridgeOverviewSensorSummaryDto
    {
        public int TotalSensors { get; set; }
        public int OnlineSensors { get; set; }
        public int OfflineSensors { get; set; }
        public int FaultSensors { get; set; }
        public DateTime? LatestRecordTime { get; set; }
    }

    public class BridgeOverviewAlarmSummaryDto
    {
        public int UnacknowledgedCount { get; set; }
        public int TodayAlarmCount { get; set; }
        public IEnumerable<BridgeOverviewAlarmItemDto> LatestAlarms { get; set; } = Array.Empty<BridgeOverviewAlarmItemDto>();
    }

    public class BridgeOverviewTaskSummaryDto
    {
        public int PendingTaskCount { get; set; }
        public int ProcessingTaskCount { get; set; }
        public int CompletedTaskCount { get; set; }
        public IEnumerable<BridgeOverviewTaskItemDto> PendingTasks { get; set; } = Array.Empty<BridgeOverviewTaskItemDto>();
    }

    public class BridgeOverviewAnalysisMaintenanceDto
    {
        public BridgeOverviewAnalysisItemDto? LatestAnalysis { get; set; }
        public IEnumerable<BridgeOverviewAnalysisItemDto> RecentAnalysisList { get; set; } = Array.Empty<BridgeOverviewAnalysisItemDto>();
        public IEnumerable<BridgeOverviewMaintenanceRecordItemDto> RecentMaintenanceRecords { get; set; } = Array.Empty<BridgeOverviewMaintenanceRecordItemDto>();
    }

    public class BridgeOverviewSensorItemDto
    {
        public int SensorId { get; set; }
        public string SensorCode { get; set; } = string.Empty;
        public string? SensorTypeName { get; set; }
        public string? Location { get; set; }
        public string Status { get; set; } = string.Empty;
    }

    public class BridgeOverviewAlarmItemDto
    {
        public int AlarmId { get; set; }
        public DateTime AlarmTime { get; set; }
        public string AlarmType { get; set; } = string.Empty;
        public string AlarmLevel { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public bool IsAcknowledged { get; set; }
    }

    public class BridgeOverviewTaskItemDto
    {
        public int TaskId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string? AssignedUserName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? DueDate { get; set; }
    }

    public class BridgeOverviewAnalysisItemDto
    {
        public int AnalysisId { get; set; }
        public string? AnalysisTypeName { get; set; }
        public DateTime AnalysisTime { get; set; }
        public decimal? HealthIndex { get; set; }
        public decimal? FrequencyScore { get; set; }
        public decimal? StrainScore { get; set; }
        public decimal? DisplacementScore { get; set; }
        public decimal? AccelerationScore { get; set; }
        public decimal? WindScore { get; set; }
        public decimal? TrafficScore { get; set; }
    }

    public class BridgeOverviewMaintenanceRecordItemDto
    {
        public int RecordId { get; set; }
        public int? TaskId { get; set; }
        public DateTime MaintenanceDate { get; set; }
        public string MaintenanceType { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? PerformedBy { get; set; }
        public decimal? Cost { get; set; }
    }
}
