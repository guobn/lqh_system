using Microsoft.EntityFrameworkCore;
using System.Entity.Models;
using System.EntityFrameworkCore;
using System.IService;

namespace System.Service
{
    public class MyWorkspaceService : IMyWorkspaceService
    {
        private const int DefaultTaskLimit = 5;
        private const int DefaultRecordLimit = 5;
        private const int MaxLimit = 50;

        private readonly BridgeDbContext _dbContext;

        public MyWorkspaceService(BridgeDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<MyWorkspaceProfileDto?> GetProfileAsync(int userId)
        {
            var user = await _dbContext.Set<User>()
                .Include(item => item.UserRoles)
                    .ThenInclude(item => item.Role)
                .FirstOrDefaultAsync(item => item.UserId == userId);

            if (user == null)
            {
                return null;
            }

            return new MyWorkspaceProfileDto
            {
                UserId = user.UserId,
                Username = user.Username,
                FullName = user.FullName,
                Email = user.Email,
                Phone = user.Phone,
                LastLoginAt = user.LastLoginAt,
                Roles = user.UserRoles
                    .Where(item => item.Role != null)
                    .Select(item => item.Role.RoleName)
                    .ToList()
            };
        }

        public async Task<IEnumerable<MaintenanceTaskListItemDto>> GetMyTasksAsync(
            int userId,
            MyWorkspaceTaskQueryRequest request)
        {
            var query = _dbContext.Set<MaintenanceTask>()
                .Include(item => item.Bridge)
                .Include(item => item.AssignedUser)
                .Include(item => item.Creator)
                .Include(item => item.MaintenanceRecords)
                .Where(item => item.AssignedTo == userId);

            if (request.BridgeId.HasValue)
            {
                query = query.Where(item => item.BridgeId == request.BridgeId.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.Keyword))
            {
                var keyword = request.Keyword.Trim();
                query = query.Where(item =>
                    item.Title.Contains(keyword) ||
                    (item.Description != null && item.Description.Contains(keyword)));
            }

            var statusGroup = (request.StatusGroup ?? "todo").Trim().ToLowerInvariant();
            query = statusGroup switch
            {
                "completed" => query.Where(item => item.Status == "已完成"),
                "all" => query,
                _ => query.Where(item => item.Status == "待处理" || item.Status == "处理中")
            };

            var limit = NormalizeLimit(request.Limit, DefaultTaskLimit);
            var orderedQuery = statusGroup switch
            {
                "completed" => query
                    .OrderByDescending(item => item.CompletedAt ?? item.CreatedAt)
                    .ThenByDescending(item => item.CreatedAt),
                _ => query
                    .OrderBy(item => item.Status == "待处理" ? 0 : item.Status == "处理中" ? 1 : 2)
                    .ThenBy(item => item.DueDate ?? DateTime.MaxValue)
                    .ThenByDescending(item => item.CreatedAt)
            };

            var tasks = await orderedQuery
                .Take(limit)
                .ToListAsync();

            return tasks.Select(ToTaskDto);
        }

        public async Task<IEnumerable<MaintenanceRecordListItemDto>> GetMyRecordsAsync(
            int userId,
            MyWorkspaceRecordQueryRequest request)
        {
            if (request.StartDate.HasValue && request.EndDate.HasValue && request.StartDate > request.EndDate)
            {
                throw new InvalidOperationException("开始日期不能晚于结束日期。");
            }

            var query = _dbContext.Set<MaintenanceRecord>()
                .Include(item => item.Bridge)
                .Include(item => item.MaintenanceTask)
                    .ThenInclude(item => item.AssignedUser)
                .Where(item => item.MaintenanceTask != null && item.MaintenanceTask.AssignedTo == userId);

            if (request.BridgeId.HasValue)
            {
                query = query.Where(item => item.BridgeId == request.BridgeId.Value);
            }

            if (request.TaskId.HasValue)
            {
                query = query.Where(item => item.TaskId == request.TaskId.Value);
            }

            if (request.StartDate.HasValue)
            {
                var start = request.StartDate.Value.Date;
                query = query.Where(item => item.MaintenanceDate >= start);
            }

            if (request.EndDate.HasValue)
            {
                var end = request.EndDate.Value.Date.AddDays(1).AddTicks(-1);
                query = query.Where(item => item.MaintenanceDate <= end);
            }

            var limit = NormalizeLimit(request.Limit, DefaultRecordLimit);
            var records = await query
                .OrderByDescending(item => item.MaintenanceDate)
                .ThenByDescending(item => item.CreatedAt)
                .Take(limit)
                .ToListAsync();

            return records.Select(ToRecordDto);
        }

        private static int NormalizeLimit(int? limit, int defaultValue)
        {
            if (!limit.HasValue || limit.Value <= 0)
            {
                return defaultValue;
            }

            return Math.Min(limit.Value, MaxLimit);
        }

        private static MaintenanceTaskListItemDto ToTaskDto(MaintenanceTask item)
        {
            return new MaintenanceTaskListItemDto
            {
                TaskId = item.TaskId,
                BridgeId = item.BridgeId,
                BridgeName = item.Bridge?.BridgeName ?? string.Empty,
                Title = item.Title,
                Description = item.Description,
                Priority = item.Priority,
                Status = item.Status,
                AssignedTo = item.AssignedTo,
                AssignedUserName = item.AssignedUser?.FullName ?? item.AssignedUser?.Username,
                CreatedBy = item.CreatedBy,
                CreatedByName = item.Creator?.FullName ?? item.Creator?.Username,
                CreatedAt = item.CreatedAt,
                DueDate = item.DueDate,
                CompletedAt = item.CompletedAt,
                CompletionNotes = item.CompletionNotes,
                MaintenanceRecordCount = item.MaintenanceRecords?.Count ?? 0,
                CanDelete = false
            };
        }

        private static MaintenanceRecordListItemDto ToRecordDto(MaintenanceRecord item)
        {
            return new MaintenanceRecordListItemDto
            {
                RecordId = item.RecordId,
                BridgeId = item.BridgeId,
                BridgeName = item.Bridge?.BridgeName ?? string.Empty,
                TaskId = item.TaskId,
                TaskTitle = item.MaintenanceTask?.Title ?? string.Empty,
                TaskAssignedTo = item.MaintenanceTask?.AssignedTo,
                TaskAssignedUserName = item.MaintenanceTask?.AssignedUser?.FullName ?? item.MaintenanceTask?.AssignedUser?.Username,
                MaintenanceDate = item.MaintenanceDate,
                MaintenanceType = item.MaintenanceType,
                Description = item.Description,
                PerformedBy = item.PerformedBy,
                Cost = item.Cost,
                Attachments = item.Attachments,
                CreatedAt = item.CreatedAt,
                CanDelete = false
            };
        }
    }
}
