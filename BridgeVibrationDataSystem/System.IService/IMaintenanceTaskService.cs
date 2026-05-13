using System.Entity.Models;

namespace System.IService
{
    public interface IMaintenanceTaskService
    {
        Task<AlarmMaintenanceTaskResult> CreateFromAlarmAsync(
            CreateMaintenanceTaskFromAlarmRequest request,
            int currentUserId,
            IEnumerable<string> currentRoles,
            string? ipAddress);

        Task<IEnumerable<MaintenanceTaskListItemDto>> GetListAsync(
            MaintenanceTaskQueryRequest request,
            int currentUserId,
            IEnumerable<string> currentRoles);

        Task<MaintenanceTaskDetailDto?> GetByIdAsync(
            int taskId,
            int currentUserId,
            IEnumerable<string> currentRoles);

        Task<MaintenanceTaskDetailDto> CreateAsync(
            MaintenanceTaskCreateRequest request,
            int currentUserId,
            IEnumerable<string> currentRoles,
            string? ipAddress);

        Task<MaintenanceTaskDetailDto> UpdateAsync(
            int taskId,
            MaintenanceTaskUpdateRequest request,
            int currentUserId,
            IEnumerable<string> currentRoles,
            string? ipAddress);

        Task<MaintenanceTaskDetailDto> UpdateStatusAsync(
            int taskId,
            MaintenanceTaskStatusUpdateRequest request,
            int currentUserId,
            IEnumerable<string> currentRoles,
            string? ipAddress);

        Task DeleteAsync(
            int taskId,
            int currentUserId,
            IEnumerable<string> currentRoles,
            string? ipAddress);
    }

    public class CreateMaintenanceTaskFromAlarmRequest
    {
        public int AlarmId { get; set; }
        public int? AssignedTo { get; set; }
        public DateTime? DueDate { get; set; }
        public string? Priority { get; set; }
        public string? Remark { get; set; }
    }

    public class MaintenanceTaskQueryRequest
    {
        public int? BridgeId { get; set; }
        public string? Status { get; set; }
        public string? Priority { get; set; }
        public int? AssignedTo { get; set; }
        public string? Keyword { get; set; }
    }

    public class MaintenanceTaskCreateRequest
    {
        public int BridgeId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Priority { get; set; } = string.Empty;
        public int? AssignedTo { get; set; }
        public DateTime? DueDate { get; set; }
    }

    public class MaintenanceTaskUpdateRequest
    {
        public int BridgeId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Priority { get; set; } = string.Empty;
        public int? AssignedTo { get; set; }
        public DateTime? DueDate { get; set; }
    }

    public class MaintenanceTaskStatusUpdateRequest
    {
        public string Status { get; set; } = string.Empty;
        public string? CompletionNotes { get; set; }
    }

    public class AlarmMaintenanceTaskResult
    {
        public int AlarmId { get; set; }
        public int TaskId { get; set; }
        public bool AlarmAcknowledged { get; set; }
        public MaintenanceTaskSummary Task { get; set; } = new();
    }

    public class MaintenanceTaskSummary
    {
        public int TaskId { get; set; }
        public int BridgeId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public int? AssignedTo { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? DueDate { get; set; }
    }

    public class MaintenanceTaskListItemDto
    {
        public int TaskId { get; set; }
        public int BridgeId { get; set; }
        public string BridgeName { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Priority { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public int? AssignedTo { get; set; }
        public string? AssignedUserName { get; set; }
        public int? CreatedBy { get; set; }
        public string? CreatedByName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? CompletedAt { get; set; }
        public string? CompletionNotes { get; set; }
        public int MaintenanceRecordCount { get; set; }
        public bool CanDelete { get; set; }
    }

    public class MaintenanceTaskDetailDto : MaintenanceTaskListItemDto
    {
    }
}
