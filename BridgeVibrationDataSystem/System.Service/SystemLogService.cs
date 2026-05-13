using Microsoft.EntityFrameworkCore;
using System.Entity.Models;
using System.EntityFrameworkCore;
using System.IRepository;
using System.IService;

namespace System.Service
{
    public class SystemLogService : ISystemLogService
    {
        private static readonly HashSet<string> AllowedRoles = new(StringComparer.OrdinalIgnoreCase)
        {
            "系统管理员",
            "数据监测工程师",
            "Administrator",
            "SystemAdmin",
            "Engineer"
        };

        private readonly IRepository<SystemLog> _systemLogRepository;
        private readonly BridgeDbContext _dbContext;

        public SystemLogService(
            IRepository<SystemLog> systemLogRepository,
            BridgeDbContext dbContext)
        {
            _systemLogRepository = systemLogRepository;
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<SystemLogListItemDto>> GetListAsync(
            SystemLogQueryRequest request,
            int currentUserId,
            IEnumerable<string> currentRoles)
        {
            ValidateRoles(currentRoles);

            var query = BuildQuery();

            if (request.UserId.HasValue)
            {
                query = query.Where(log => log.UserId == request.UserId.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.Action))
            {
                var action = request.Action.Trim();
                query = query.Where(log => log.Action == action);
            }

            if (request.StartDate.HasValue)
            {
                var start = request.StartDate.Value.Date;
                query = query.Where(log => log.LogTime >= start);
            }

            if (request.EndDate.HasValue)
            {
                var end = request.EndDate.Value.Date.AddDays(1).AddTicks(-1);
                query = query.Where(log => log.LogTime <= end);
            }

            if (!string.IsNullOrWhiteSpace(request.Keyword))
            {
                var keyword = request.Keyword.Trim();
                query = query.Where(log =>
                    log.Action.Contains(keyword) ||
                    (log.Details != null && log.Details.Contains(keyword)));
            }

            var logs = await query
                .OrderByDescending(log => log.LogTime)
                .ThenByDescending(log => log.LogId)
                .ToListAsync();

            return logs.Select(ToListItemDto);
        }

        public async Task<SystemLogDetailDto?> GetByIdAsync(
            long logId,
            int currentUserId,
            IEnumerable<string> currentRoles)
        {
            ValidateRoles(currentRoles);

            var log = await BuildQuery()
                .FirstOrDefaultAsync(item => item.LogId == logId);

            return log == null ? null : ToDetailDto(log);
        }

        public async Task WriteAsync(
            int? userId,
            string action,
            string? details,
            string? ipAddress)
        {
            if (string.IsNullOrWhiteSpace(action))
            {
                return;
            }

            await _systemLogRepository.AddAsync(new SystemLog
            {
                UserId = userId,
                LogTime = DateTime.Now,
                Action = action.Trim(),
                Details = Truncate(details?.Trim(), 1000),
                IPAddress = Truncate(ipAddress?.Trim(), 100)
            });
        }

        private IQueryable<SystemLog> BuildQuery()
        {
            return _dbContext.Set<SystemLog>()
                .Include(log => log.User);
        }

        private static void ValidateRoles(IEnumerable<string> roles)
        {
            var normalizedRoles = roles
                .Where(role => !string.IsNullOrWhiteSpace(role))
                .Select(role => role.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (!normalizedRoles.Any(role => AllowedRoles.Contains(role)))
            {
                throw new UnauthorizedAccessException("当前账号没有系统日志模块权限。");
            }
        }

        private static string? Truncate(string? value, int maxLength)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return value;
            }

            return value.Length <= maxLength ? value : value[..maxLength];
        }

        private static SystemLogListItemDto ToListItemDto(SystemLog log)
        {
            return new SystemLogListItemDto
            {
                LogId = log.LogId,
                LogTime = log.LogTime,
                UserId = log.UserId,
                Username = log.User?.Username,
                FullName = log.User?.FullName,
                Action = log.Action,
                Details = log.Details,
                IpAddress = log.IPAddress
            };
        }

        private static SystemLogDetailDto ToDetailDto(SystemLog log)
        {
            var listItem = ToListItemDto(log);
            return new SystemLogDetailDto
            {
                LogId = listItem.LogId,
                LogTime = listItem.LogTime,
                UserId = listItem.UserId,
                Username = listItem.Username,
                FullName = listItem.FullName,
                Action = listItem.Action,
                Details = listItem.Details,
                IpAddress = listItem.IpAddress
            };
        }
    }
}
