using Microsoft.EntityFrameworkCore;
using System.Entity.Models;
using System.EntityFrameworkCore;
using System.IRepository;
using System.IService;

namespace System.Service
{
    public class MaintenanceRecordService : IMaintenanceRecordService
    {
        private static readonly HashSet<string> AllowedRoles = new(StringComparer.OrdinalIgnoreCase)
        {
            "系统管理员",
            "养护工程师",
            "Administrator",
            "SystemAdmin",
            "MaintenanceEngineer"
        };

        private static readonly HashSet<string> MaintenanceEngineerRoles = new(StringComparer.OrdinalIgnoreCase)
        {
            "养护工程师",
            "MaintenanceEngineer"
        };

        private readonly IRepository<MaintenanceRecord> _maintenanceRecordRepository;
        private readonly IRepository<MaintenanceTask> _maintenanceTaskRepository;
        private readonly IRepository<Bridge> _bridgeRepository;
        private readonly IRepository<SystemLog> _systemLogRepository;
        private readonly BridgeDbContext _dbContext;

        public MaintenanceRecordService(
            IRepository<MaintenanceRecord> maintenanceRecordRepository,
            IRepository<MaintenanceTask> maintenanceTaskRepository,
            IRepository<Bridge> bridgeRepository,
            IRepository<SystemLog> systemLogRepository,
            BridgeDbContext dbContext)
        {
            _maintenanceRecordRepository = maintenanceRecordRepository;
            _maintenanceTaskRepository = maintenanceTaskRepository;
            _bridgeRepository = bridgeRepository;
            _systemLogRepository = systemLogRepository;
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<MaintenanceRecordListItemDto>> GetListAsync(
            MaintenanceRecordQueryRequest request,
            int currentUserId,
            IEnumerable<string> currentRoles)
        {
            var normalizedRoles = ValidateRoles(currentRoles);
            var query = BuildRecordQuery();

            if (request.BridgeId.HasValue)
            {
                query = query.Where(record => record.BridgeId == request.BridgeId.Value);
            }

            if (request.TaskId.HasValue)
            {
                query = query.Where(record => record.TaskId == request.TaskId.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.MaintenanceType))
            {
                var type = request.MaintenanceType.Trim();
                query = query.Where(record => record.MaintenanceType == type);
            }

            if (request.StartDate.HasValue)
            {
                var start = request.StartDate.Value.Date;
                query = query.Where(record => record.MaintenanceDate >= start);
            }

            if (request.EndDate.HasValue)
            {
                var end = request.EndDate.Value.Date.AddDays(1).AddTicks(-1);
                query = query.Where(record => record.MaintenanceDate <= end);
            }

            if (IsMaintenanceEngineer(normalizedRoles))
            {
                query = query.Where(record => record.MaintenanceTask != null && record.MaintenanceTask.AssignedTo == currentUserId);
            }

            var records = await query
                .OrderByDescending(record => record.MaintenanceDate)
                .ThenByDescending(record => record.CreatedAt)
                .ToListAsync();

            return records.Select(record => ToListItemDto(record, normalizedRoles, currentUserId));
        }

        public async Task<MaintenanceRecordDetailDto?> GetByIdAsync(
            int recordId,
            int currentUserId,
            IEnumerable<string> currentRoles)
        {
            var normalizedRoles = ValidateRoles(currentRoles);
            var record = await BuildRecordQuery().FirstOrDefaultAsync(item => item.RecordId == recordId);
            if (record == null)
            {
                return null;
            }

            EnsureRecordAccess(record, currentUserId, normalizedRoles);
            return ToDetailDto(record, normalizedRoles, currentUserId);
        }

        public async Task<MaintenanceRecordDetailDto> CreateAsync(
            MaintenanceRecordCreateRequest request,
            int currentUserId,
            IEnumerable<string> currentRoles,
            string? ipAddress)
        {
            var normalizedRoles = ValidateRoles(currentRoles);
            var task = await ValidateInputAsync(request, currentUserId, normalizedRoles);

            var record = new MaintenanceRecord
            {
                BridgeId = request.BridgeId,
                TaskId = request.TaskId,
                MaintenanceDate = request.MaintenanceDate,
                MaintenanceType = request.MaintenanceType.Trim(),
                Description = request.Description.Trim(),
                PerformedBy = Truncate(request.PerformedBy?.Trim(), 100),
                Cost = request.Cost,
                Attachments = Truncate(request.Attachments?.Trim(), 500),
                CreatedAt = DateTime.Now
            };

            await _maintenanceRecordRepository.AddAsync(record);
            await WriteSystemLogAsync(
                currentUserId,
                "MaintenanceRecordCreate",
                $"记录编号:{record.RecordId};任务编号:{task.TaskId};桥梁编号:{record.BridgeId}",
                ipAddress);

            var createdRecord = await BuildRecordQuery().FirstAsync(item => item.RecordId == record.RecordId);
            return ToDetailDto(createdRecord, normalizedRoles, currentUserId);
        }

        public async Task<MaintenanceRecordDetailDto> UpdateAsync(
            int recordId,
            MaintenanceRecordUpdateRequest request,
            int currentUserId,
            IEnumerable<string> currentRoles,
            string? ipAddress)
        {
            var normalizedRoles = ValidateRoles(currentRoles);
            var existingRecord = await BuildRecordQuery().FirstOrDefaultAsync(item => item.RecordId == recordId);
            if (existingRecord == null)
            {
                throw new KeyNotFoundException("维修记录不存在。");
            }

            EnsureRecordAccess(existingRecord, currentUserId, normalizedRoles);
            var task = await ValidateInputAsync(request, currentUserId, normalizedRoles);

            existingRecord.BridgeId = request.BridgeId;
            existingRecord.TaskId = request.TaskId;
            existingRecord.MaintenanceDate = request.MaintenanceDate;
            existingRecord.MaintenanceType = request.MaintenanceType.Trim();
            existingRecord.Description = request.Description.Trim();
            existingRecord.PerformedBy = Truncate(request.PerformedBy?.Trim(), 100);
            existingRecord.Cost = request.Cost;
            existingRecord.Attachments = Truncate(request.Attachments?.Trim(), 500);

            await _maintenanceRecordRepository.UpdateAsync(existingRecord);
            await WriteSystemLogAsync(
                currentUserId,
                "MaintenanceRecordUpdate",
                $"记录编号:{existingRecord.RecordId};任务编号:{task.TaskId};桥梁编号:{existingRecord.BridgeId}",
                ipAddress);

            var updatedRecord = await BuildRecordQuery().FirstAsync(item => item.RecordId == existingRecord.RecordId);
            return ToDetailDto(updatedRecord, normalizedRoles, currentUserId);
        }

        public async Task DeleteAsync(
            int recordId,
            int currentUserId,
            IEnumerable<string> currentRoles,
            string? ipAddress)
        {
            var normalizedRoles = ValidateRoles(currentRoles);
            var record = await BuildRecordQuery().FirstOrDefaultAsync(item => item.RecordId == recordId);
            if (record == null)
            {
                throw new KeyNotFoundException("维修记录不存在。");
            }

            EnsureRecordAccess(record, currentUserId, normalizedRoles);

            await _maintenanceRecordRepository.DeleteAsync(record);
            await WriteSystemLogAsync(
                currentUserId,
                "MaintenanceRecordDelete",
                $"记录编号:{record.RecordId};任务编号:{record.TaskId};桥梁编号:{record.BridgeId}",
                ipAddress);
        }

        private IQueryable<MaintenanceRecord> BuildRecordQuery()
        {
            return _dbContext.Set<MaintenanceRecord>()
                .Include(record => record.Bridge)
                .Include(record => record.MaintenanceTask)
                    .ThenInclude(task => task.AssignedUser);
        }

        private async Task<MaintenanceTask> ValidateInputAsync(
            MaintenanceRecordCreateRequest request,
            int currentUserId,
            IEnumerable<string> currentRoles)
        {
            if (request.BridgeId <= 0 || !await _bridgeRepository.ExistsAsync(bridge => bridge.BridgeId == request.BridgeId))
            {
                throw new InvalidOperationException("所属桥梁不存在。");
            }

            if (request.TaskId <= 0)
            {
                throw new InvalidOperationException("必须关联具体养护任务。");
            }

            var task = await _maintenanceTaskRepository.GetByIdAsync(request.TaskId);
            if (task == null)
            {
                throw new InvalidOperationException("关联任务不存在。");
            }

            if (task.BridgeId != request.BridgeId)
            {
                throw new InvalidOperationException("维修记录的桥梁与关联任务不一致。");
            }

            if (IsMaintenanceEngineer(currentRoles) && task.AssignedTo != currentUserId)
            {
                throw new UnauthorizedAccessException("养护工程师只能登记自己任务的维修记录。");
            }

            if (string.IsNullOrWhiteSpace(request.MaintenanceType))
            {
                throw new InvalidOperationException("维修类型不能为空。");
            }

            if (string.IsNullOrWhiteSpace(request.Description))
            {
                throw new InvalidOperationException("维修描述不能为空。");
            }

            if (request.MaintenanceDate > DateTime.Now.AddMinutes(1))
            {
                throw new InvalidOperationException("维修日期不能晚于当前时间。");
            }

            if (request.Cost.HasValue && request.Cost.Value < 0)
            {
                throw new InvalidOperationException("维修费用不能为负数。");
            }

            return task;
        }

        private async Task WriteSystemLogAsync(int currentUserId, string action, string details, string? ipAddress)
        {
            await _systemLogRepository.AddAsync(new SystemLog
            {
                UserId = currentUserId,
                LogTime = DateTime.Now,
                Action = action,
                Details = details,
                IPAddress = ipAddress
            });
        }

        private static List<string> ValidateRoles(IEnumerable<string> roles)
        {
            var normalizedRoles = roles
                .Where(role => !string.IsNullOrWhiteSpace(role))
                .Select(role => role.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (!normalizedRoles.Any(role => AllowedRoles.Contains(role)))
            {
                throw new UnauthorizedAccessException("当前用户无权使用维修记录功能。");
            }

            return normalizedRoles;
        }

        private static bool IsMaintenanceEngineer(IEnumerable<string> roles)
        {
            return roles.Any(role => MaintenanceEngineerRoles.Contains(role));
        }

        private static void EnsureRecordAccess(MaintenanceRecord record, int currentUserId, IEnumerable<string> roles)
        {
            if (IsMaintenanceEngineer(roles) && record.MaintenanceTask?.AssignedTo != currentUserId)
            {
                throw new UnauthorizedAccessException("养护工程师只能操作自己任务关联的维修记录。");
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

        private static MaintenanceRecordListItemDto ToListItemDto(MaintenanceRecord record, IEnumerable<string> roles, int currentUserId)
        {
            return new MaintenanceRecordListItemDto
            {
                RecordId = record.RecordId,
                BridgeId = record.BridgeId,
                BridgeName = record.Bridge?.BridgeName ?? string.Empty,
                TaskId = record.TaskId,
                TaskTitle = record.MaintenanceTask?.Title ?? string.Empty,
                TaskAssignedTo = record.MaintenanceTask?.AssignedTo,
                TaskAssignedUserName = record.MaintenanceTask?.AssignedUser?.FullName ?? record.MaintenanceTask?.AssignedUser?.Username,
                MaintenanceDate = record.MaintenanceDate,
                MaintenanceType = record.MaintenanceType,
                Description = record.Description,
                PerformedBy = record.PerformedBy,
                Cost = record.Cost,
                Attachments = record.Attachments,
                CreatedAt = record.CreatedAt,
                CanDelete = !IsMaintenanceEngineer(roles) || record.MaintenanceTask?.AssignedTo == currentUserId
            };
        }

        private static MaintenanceRecordDetailDto ToDetailDto(MaintenanceRecord record, IEnumerable<string> roles, int currentUserId)
        {
            var listItem = ToListItemDto(record, roles, currentUserId);
            return new MaintenanceRecordDetailDto
            {
                RecordId = listItem.RecordId,
                BridgeId = listItem.BridgeId,
                BridgeName = listItem.BridgeName,
                TaskId = listItem.TaskId,
                TaskTitle = listItem.TaskTitle,
                TaskAssignedTo = listItem.TaskAssignedTo,
                TaskAssignedUserName = listItem.TaskAssignedUserName,
                MaintenanceDate = listItem.MaintenanceDate,
                MaintenanceType = listItem.MaintenanceType,
                Description = listItem.Description,
                PerformedBy = listItem.PerformedBy,
                Cost = listItem.Cost,
                Attachments = listItem.Attachments,
                CreatedAt = listItem.CreatedAt,
                CanDelete = listItem.CanDelete
            };
        }
    }
}
