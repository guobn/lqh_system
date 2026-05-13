using System.Entity.Models;

namespace System.IService
{
    public interface IMyWorkspaceService
    {
        Task<MyWorkspaceProfileDto?> GetProfileAsync(int userId);

        Task<IEnumerable<MaintenanceTaskListItemDto>> GetMyTasksAsync(
            int userId,
            MyWorkspaceTaskQueryRequest request);

        Task<IEnumerable<MaintenanceRecordListItemDto>> GetMyRecordsAsync(
            int userId,
            MyWorkspaceRecordQueryRequest request);
    }

    public class MyWorkspaceTaskQueryRequest
    {
        public string? StatusGroup { get; set; }
        public int? BridgeId { get; set; }
        public string? Keyword { get; set; }
        public int? Limit { get; set; }
    }

    public class MyWorkspaceRecordQueryRequest
    {
        public int? BridgeId { get; set; }
        public int? TaskId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? Limit { get; set; }
    }

    public class MyWorkspaceProfileDto
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public List<string> Roles { get; set; } = new();
        public DateTime? LastLoginAt { get; set; }
    }
}
