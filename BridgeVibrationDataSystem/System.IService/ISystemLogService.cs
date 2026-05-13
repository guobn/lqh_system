namespace System.IService
{
    public interface ISystemLogService
    {
        Task<IEnumerable<SystemLogListItemDto>> GetListAsync(
            SystemLogQueryRequest request,
            int currentUserId,
            IEnumerable<string> currentRoles);

        Task<SystemLogDetailDto?> GetByIdAsync(
            long logId,
            int currentUserId,
            IEnumerable<string> currentRoles);

        Task WriteAsync(
            int? userId,
            string action,
            string? details,
            string? ipAddress);
    }

    public class SystemLogQueryRequest
    {
        public int? UserId { get; set; }
        public string? Action { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? Keyword { get; set; }
    }

    public class SystemLogListItemDto
    {
        public long LogId { get; set; }
        public DateTime LogTime { get; set; }
        public int? UserId { get; set; }
        public string? Username { get; set; }
        public string? FullName { get; set; }
        public string Action { get; set; } = string.Empty;
        public string? Details { get; set; }
        public string? IpAddress { get; set; }
    }

    public class SystemLogDetailDto : SystemLogListItemDto
    {
    }
}
