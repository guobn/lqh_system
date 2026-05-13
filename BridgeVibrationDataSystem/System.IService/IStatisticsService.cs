namespace System.IService
{
    public interface IStatisticsService
    {
        Task<AlarmTaskStatisticsDto> GetAlarmTaskStatisticsAsync(AlarmTaskStatisticsQueryRequest request);
    }

    public class AlarmTaskStatisticsQueryRequest
    {
        public int? BridgeId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? AssignedTo { get; set; }
    }

    public class AlarmTaskStatisticsDto
    {
        public AlarmTaskStatisticsFilterInfoDto FilterInfo { get; set; } = new();
        public AlarmTaskStatisticsAlarmSummaryDto AlarmSummary { get; set; } = new();
        public AlarmTaskStatisticsTaskSummaryDto TaskSummary { get; set; } = new();
        public AlarmTaskStatisticsTrendDto Trend { get; set; } = new();
        public IEnumerable<AlarmTaskStatisticsOwnerItemDto> TaskByOwner { get; set; } = Array.Empty<AlarmTaskStatisticsOwnerItemDto>();
    }

    public class AlarmTaskStatisticsFilterInfoDto
    {
        public int BridgeId { get; set; }
        public string BridgeName { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int? AssignedTo { get; set; }
        public string? AssignedUserName { get; set; }
    }

    public class AlarmTaskStatisticsAlarmSummaryDto
    {
        public int Total { get; set; }
        public int Unacknowledged { get; set; }
        public int Acknowledged { get; set; }
        public int Resolved { get; set; }
        public int TodayCount { get; set; }
        public int RedLevel { get; set; }
        public int OrangeLevel { get; set; }
        public int YellowLevel { get; set; }
    }

    public class AlarmTaskStatisticsTaskSummaryDto
    {
        public int Total { get; set; }
        public int PendingCount { get; set; }
        public int ProcessingCount { get; set; }
        public int CompletedCount { get; set; }
        public int OverdueCount { get; set; }
    }

    public class AlarmTaskStatisticsTrendDto
    {
        public IEnumerable<string> Dates { get; set; } = Array.Empty<string>();
        public IEnumerable<int> AlarmCreatedSeries { get; set; } = Array.Empty<int>();
        public IEnumerable<int> AlarmAcknowledgedSeries { get; set; } = Array.Empty<int>();
        public IEnumerable<int> TaskCreatedSeries { get; set; } = Array.Empty<int>();
        public IEnumerable<int> TaskCompletedSeries { get; set; } = Array.Empty<int>();
    }

    public class AlarmTaskStatisticsOwnerItemDto
    {
        public int? AssignedTo { get; set; }
        public string AssignedUserName { get; set; } = string.Empty;
        public int PendingCount { get; set; }
        public int ProcessingCount { get; set; }
        public int CompletedCount { get; set; }
        public int TotalCount { get; set; }
    }
}
