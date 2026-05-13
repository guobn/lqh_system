using System.Entity.Models;

namespace System.IService
{
    public interface IMaintenanceRecordService
    {
        Task<IEnumerable<MaintenanceRecordListItemDto>> GetListAsync(
            MaintenanceRecordQueryRequest request,
            int currentUserId,
            IEnumerable<string> currentRoles);

        Task<MaintenanceRecordDetailDto?> GetByIdAsync(
            int recordId,
            int currentUserId,
            IEnumerable<string> currentRoles);

        Task<MaintenanceRecordDetailDto> CreateAsync(
            MaintenanceRecordCreateRequest request,
            int currentUserId,
            IEnumerable<string> currentRoles,
            string? ipAddress);

        Task<MaintenanceRecordDetailDto> UpdateAsync(
            int recordId,
            MaintenanceRecordUpdateRequest request,
            int currentUserId,
            IEnumerable<string> currentRoles,
            string? ipAddress);

        Task DeleteAsync(
            int recordId,
            int currentUserId,
            IEnumerable<string> currentRoles,
            string? ipAddress);
    }

    public class MaintenanceRecordQueryRequest
    {
        public int? BridgeId { get; set; }
        public int? TaskId { get; set; }
        public string? MaintenanceType { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }

    public class MaintenanceRecordCreateRequest
    {
        public int BridgeId { get; set; }
        public int TaskId { get; set; }
        public DateTime MaintenanceDate { get; set; }
        public string MaintenanceType { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? PerformedBy { get; set; }
        public decimal? Cost { get; set; }
        public string? Attachments { get; set; }
    }

    public class MaintenanceRecordUpdateRequest : MaintenanceRecordCreateRequest
    {
    }

    public class MaintenanceRecordListItemDto
    {
        public int RecordId { get; set; }
        public int BridgeId { get; set; }
        public string BridgeName { get; set; } = string.Empty;
        public int? TaskId { get; set; }
        public string TaskTitle { get; set; } = string.Empty;
        public int? TaskAssignedTo { get; set; }
        public string? TaskAssignedUserName { get; set; }
        public DateTime MaintenanceDate { get; set; }
        public string MaintenanceType { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? PerformedBy { get; set; }
        public decimal? Cost { get; set; }
        public string? Attachments { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool CanDelete { get; set; }
    }

    public class MaintenanceRecordDetailDto : MaintenanceRecordListItemDto
    {
    }
}
