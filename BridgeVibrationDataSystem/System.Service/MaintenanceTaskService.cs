using Microsoft.EntityFrameworkCore;
using System.Entity.Models;
using System.EntityFrameworkCore;
using System.IRepository;
using System.IService;

namespace System.Service
{
    public class MaintenanceTaskService : IMaintenanceTaskService
    {
        private static readonly HashSet<string> ModuleRoles = new(StringComparer.OrdinalIgnoreCase)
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

        private static readonly HashSet<string> AlarmTransferRoles = new(StringComparer.OrdinalIgnoreCase)
        {
            "系统管理员",
            "数据监测工程师",
            "普通操作员",
            "Administrator",
            "SystemAdmin",
            "Engineer",
            "Operator"
        };

        private static readonly HashSet<string> ValidPriorities = new(StringComparer.OrdinalIgnoreCase)
        {
            "高",
            "中",
            "低"
        };

        private static readonly HashSet<string> ValidStatuses = new(StringComparer.OrdinalIgnoreCase)
        {
            "待处理",
            "处理中",
            "已完成"
        };

        private readonly IRepository<MaintenanceTask> _maintenanceTaskRepository;
        private readonly IRepository<SystemLog> _systemLogRepository;
        private readonly IRepository<User> _userRepository;
        private readonly IRepository<Bridge> _bridgeRepository;
        private readonly IAlarmService _alarmService;
        private readonly BridgeDbContext _dbContext;

        public MaintenanceTaskService(
            IRepository<MaintenanceTask> maintenanceTaskRepository,
            IRepository<SystemLog> systemLogRepository,
            IRepository<User> userRepository,
            IRepository<Bridge> bridgeRepository,
            IAlarmService alarmService,
            BridgeDbContext dbContext)
        {
            _maintenanceTaskRepository = maintenanceTaskRepository;
            _systemLogRepository = systemLogRepository;
            _userRepository = userRepository;
            _bridgeRepository = bridgeRepository;
            _alarmService = alarmService;
            _dbContext = dbContext;
        }

        public async Task<AlarmMaintenanceTaskResult> CreateFromAlarmAsync(
            CreateMaintenanceTaskFromAlarmRequest request,
            int currentUserId,
            IEnumerable<string> currentRoles,
            string? ipAddress)
        {
            var normalizedRoles = ValidateModuleRoles(currentRoles);
            EnsureAlarmTransferPermission(normalizedRoles);

            var currentUser = await RequireUserAsync(currentUserId, "当前登录用户不存在。");
            var alarm = await _alarmService.GetAlarmByIdAsync(request.AlarmId);
            if (alarm == null)
            {
                throw new KeyNotFoundException("报警记录不存在。");
            }

            var assignedTo = request.AssignedTo ?? currentUserId;
            await RequireUserAsync(assignedTo, "指定的负责人不存在。");

            var task = new MaintenanceTask
            {
                BridgeId = alarm.BridgeId,
                Title = Truncate($"[报警处置] {alarm.AlarmType}-{alarm.BridgeId}", 200) ?? string.Empty,
                Description = BuildDescription(alarm, request.Remark),
                Priority = NormalizePriority(request.Priority, alarm.AlarmLevel),
                Status = "待处理",
                AssignedTo = assignedTo,
                CreatedBy = currentUser.UserId,
                CreatedAt = DateTime.Now,
                DueDate = request.DueDate
            };

            var createdTask = await _maintenanceTaskRepository.AddAsync(task);

            if (!alarm.IsAcknowledged)
            {
                var acknowledged = await _alarmService.AcknowledgeAlarmAsync(alarm.AlarmId, currentUserId);
                if (!acknowledged)
                {
                    throw new InvalidOperationException("任务已创建，但报警自动确认失败。");
                }
            }

            await WriteSystemLogAsync(
                currentUserId,
                "AlarmCreateTask",
                $"报警编号:{alarm.AlarmId};任务编号:{createdTask.TaskId};负责人:{assignedTo};操作者:{currentUserId}",
                ipAddress);

            return new AlarmMaintenanceTaskResult
            {
                AlarmId = alarm.AlarmId,
                TaskId = createdTask.TaskId,
                AlarmAcknowledged = true,
                Task = new MaintenanceTaskSummary
                {
                    TaskId = createdTask.TaskId,
                    BridgeId = createdTask.BridgeId,
                    Title = createdTask.Title,
                    Priority = createdTask.Priority,
                    Status = createdTask.Status,
                    AssignedTo = createdTask.AssignedTo,
                    CreatedBy = createdTask.CreatedBy,
                    CreatedAt = createdTask.CreatedAt,
                    DueDate = createdTask.DueDate
                }
            };
        }

        public async Task<IEnumerable<MaintenanceTaskListItemDto>> GetListAsync(
            MaintenanceTaskQueryRequest request,
            int currentUserId,
            IEnumerable<string> currentRoles)
        {
            var normalizedRoles = ValidateModuleRoles(currentRoles);
            var query = BuildTaskQuery();

            if (request.BridgeId.HasValue)
            {
                query = query.Where(task => task.BridgeId == request.BridgeId.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.Status))
            {
                query = query.Where(task => task.Status == request.Status.Trim());
            }

            if (!string.IsNullOrWhiteSpace(request.Priority))
            {
                query = query.Where(task => task.Priority == request.Priority.Trim());
            }

            if (request.AssignedTo.HasValue)
            {
                query = query.Where(task => task.AssignedTo == request.AssignedTo.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.Keyword))
            {
                var keyword = request.Keyword.Trim();
                query = query.Where(task =>
                    task.Title.Contains(keyword) ||
                    (task.Description != null && task.Description.Contains(keyword)));
            }

            if (IsMaintenanceEngineer(normalizedRoles))
            {
                query = query.Where(task => task.AssignedTo == currentUserId);
            }

            var tasks = await query
                .OrderByDescending(task => task.CreatedAt)
                .ToListAsync();

            return tasks.Select(task => ToListItemDto(task, normalizedRoles));
        }

        public async Task<MaintenanceTaskDetailDto?> GetByIdAsync(
            int taskId,
            int currentUserId,
            IEnumerable<string> currentRoles)
        {
            var normalizedRoles = ValidateModuleRoles(currentRoles);
            var task = await BuildTaskQuery().FirstOrDefaultAsync(item => item.TaskId == taskId);
            if (task == null)
            {
                return null;
            }

            EnsureTaskAccess(task, currentUserId, normalizedRoles);
            return ToDetailDto(task, normalizedRoles);
        }

        public async Task<MaintenanceTaskDetailDto> CreateAsync(
            MaintenanceTaskCreateRequest request,
            int currentUserId,
            IEnumerable<string> currentRoles,
            string? ipAddress)
        {
            var normalizedRoles = ValidateModuleRoles(currentRoles);
            EnsureCreatePermission(normalizedRoles);

            await ValidateTaskInputAsync(request.BridgeId, request.Title, request.Priority, request.AssignedTo, request.DueDate);

            var task = new MaintenanceTask
            {
                BridgeId = request.BridgeId,
                Title = request.Title.Trim(),
                Description = Truncate(request.Description?.Trim(), 500),
                Priority = request.Priority.Trim(),
                Status = "待处理",
                AssignedTo = request.AssignedTo ?? currentUserId,
                CreatedBy = currentUserId,
                CreatedAt = DateTime.Now,
                DueDate = request.DueDate
            };

            await _maintenanceTaskRepository.AddAsync(task);
            await WriteSystemLogAsync(currentUserId, "MaintenanceTaskCreate", $"任务编号:{task.TaskId}", ipAddress);

            var createdTask = await BuildTaskQuery().FirstAsync(item => item.TaskId == task.TaskId);
            return ToDetailDto(createdTask, normalizedRoles);
        }

        public async Task<MaintenanceTaskDetailDto> UpdateAsync(
            int taskId,
            MaintenanceTaskUpdateRequest request,
            int currentUserId,
            IEnumerable<string> currentRoles,
            string? ipAddress)
        {
            var normalizedRoles = ValidateModuleRoles(currentRoles);

            var task = await _maintenanceTaskRepository.GetByIdAsync(taskId);
            if (task == null)
            {
                throw new KeyNotFoundException("养护任务不存在。");
            }

            EnsureTaskAccess(task, currentUserId, normalizedRoles);
            await ValidateTaskInputAsync(request.BridgeId, request.Title, request.Priority, request.AssignedTo, request.DueDate);

            task.BridgeId = request.BridgeId;
            task.Title = request.Title.Trim();
            task.Description = Truncate(request.Description?.Trim(), 500);
            task.Priority = request.Priority.Trim();
            task.AssignedTo = request.AssignedTo ?? task.AssignedTo ?? currentUserId;
            task.DueDate = request.DueDate;

            await _maintenanceTaskRepository.UpdateAsync(task);
            await WriteSystemLogAsync(currentUserId, "MaintenanceTaskUpdate", $"任务编号:{task.TaskId}", ipAddress);

            var updatedTask = await BuildTaskQuery().FirstAsync(item => item.TaskId == task.TaskId);
            return ToDetailDto(updatedTask, normalizedRoles);
        }

        public async Task<MaintenanceTaskDetailDto> UpdateStatusAsync(
            int taskId,
            MaintenanceTaskStatusUpdateRequest request,
            int currentUserId,
            IEnumerable<string> currentRoles,
            string? ipAddress)
        {
            var normalizedRoles = ValidateModuleRoles(currentRoles);
            ValidateStatus(request.Status);

            var task = await _maintenanceTaskRepository.GetByIdAsync(taskId);
            if (task == null)
            {
                throw new KeyNotFoundException("养护任务不存在。");
            }

            EnsureTaskAccess(task, currentUserId, normalizedRoles);

            var status = request.Status.Trim();
            if (status == "已完成" && string.IsNullOrWhiteSpace(request.CompletionNotes))
            {
                throw new InvalidOperationException("任务完成时必须填写完成说明。");
            }

            if (status == "已完成")
            {
                var hasMaintenanceRecord = await _dbContext.Set<MaintenanceRecord>()
                    .AnyAsync(record => record.TaskId == taskId);

                if (!hasMaintenanceRecord)
                {
                    throw new InvalidOperationException("任务完成前必须先登记至少一条维修记录。");
                }
            }

            task.Status = status;
            if (status == "已完成")
            {
                task.CompletedAt = DateTime.Now;
                task.CompletionNotes = Truncate(request.CompletionNotes?.Trim(), 500);
            }
            else
            {
                task.CompletedAt = null;
                task.CompletionNotes = null;
            }

            await _maintenanceTaskRepository.UpdateAsync(task);
            await WriteSystemLogAsync(
                currentUserId,
                "MaintenanceTaskStatusUpdate",
                $"任务编号:{task.TaskId};状态:{task.Status}",
                ipAddress);

            var updatedTask = await BuildTaskQuery().FirstAsync(item => item.TaskId == task.TaskId);
            return ToDetailDto(updatedTask, normalizedRoles);
        }

        public async Task DeleteAsync(
            int taskId,
            int currentUserId,
            IEnumerable<string> currentRoles,
            string? ipAddress)
        {
            var normalizedRoles = ValidateModuleRoles(currentRoles);
            EnsureDeletePermission(normalizedRoles);

            var task = await _maintenanceTaskRepository.GetByIdAsync(taskId);
            if (task == null)
            {
                throw new KeyNotFoundException("养护任务不存在。");
            }

            if (task.Status == "已完成")
            {
                throw new InvalidOperationException("已完成任务不允许删除。");
            }

            var hasRelatedRecords = await _dbContext.Set<MaintenanceRecord>().AnyAsync(record => record.TaskId == taskId);
            if (hasRelatedRecords)
            {
                throw new InvalidOperationException("该任务已关联养护记录，不能直接删除。");
            }

            await _maintenanceTaskRepository.DeleteAsync(task);
            await WriteSystemLogAsync(currentUserId, "MaintenanceTaskDelete", $"任务编号:{taskId}", ipAddress);
        }

        private IQueryable<MaintenanceTask> BuildTaskQuery()
        {
            return _dbContext.Set<MaintenanceTask>()
                .Include(task => task.Bridge)
                .Include(task => task.AssignedUser)
                .Include(task => task.Creator)
                .Include(task => task.MaintenanceRecords);
        }

        private async Task<User> RequireUserAsync(int userId, string errorMessage)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                throw new InvalidOperationException(errorMessage);
            }

            return user;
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

        private async Task ValidateTaskInputAsync(int bridgeId, string title, string priority, int? assignedTo, DateTime? dueDate)
        {
            if (bridgeId <= 0 || !await _bridgeRepository.ExistsAsync(bridge => bridge.BridgeId == bridgeId))
            {
                throw new InvalidOperationException("所属桥梁不存在。");
            }

            if (string.IsNullOrWhiteSpace(title))
            {
                throw new InvalidOperationException("任务标题不能为空。");
            }

            if (string.IsNullOrWhiteSpace(priority) || !ValidPriorities.Contains(priority.Trim()))
            {
                throw new InvalidOperationException("任务优先级不合法。");
            }

            if (assignedTo.HasValue)
            {
                await RequireUserAsync(assignedTo.Value, "指定的负责人不存在。");
            }

            if (dueDate.HasValue && dueDate.Value < DateTime.Now.AddMinutes(-1))
            {
                throw new InvalidOperationException("截止时间不能早于当前时间。");
            }
        }

        private static void ValidateStatus(string? status)
        {
            if (string.IsNullOrWhiteSpace(status) || !ValidStatuses.Contains(status.Trim()))
            {
                throw new InvalidOperationException("任务状态不合法。");
            }
        }

        private static string NormalizePriority(string? priority, string? alarmLevel)
        {
            if (!string.IsNullOrWhiteSpace(priority))
            {
                var normalized = priority.Trim();
                if (!ValidPriorities.Contains(normalized))
                {
                    throw new InvalidOperationException("任务优先级不合法。");
                }

                return normalized;
            }

            return alarmLevel?.Trim() switch
            {
                "红色" => "高",
                "橙色" => "中",
                "黄色" => "低",
                _ => "中"
            };
        }

        private static string BuildDescription(AlarmRecord alarm, string? remark)
        {
            var parts = new List<string>
            {
                $"报警编号：{alarm.AlarmId}",
                $"报警等级：{alarm.AlarmLevel}",
                $"报警类型：{alarm.AlarmType}",
                $"报警值：{alarm.Value?.ToString() ?? "-"}",
                $"阈值：{alarm.Threshold?.ToString() ?? "-"}",
                $"报警时间：{alarm.AlarmTime:yyyy-MM-dd HH:mm:ss}"
            };

            if (!string.IsNullOrWhiteSpace(remark))
            {
                parts.Add($"备注：{remark.Trim()}");
            }

            return Truncate(string.Join("；", parts), 500) ?? string.Empty;
        }

        private static string? Truncate(string? value, int maxLength)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return value;
            }

            return value.Length <= maxLength ? value : value[..maxLength];
        }

        private static List<string> ValidateModuleRoles(IEnumerable<string> roles)
        {
            var normalizedRoles = roles
                .Where(role => !string.IsNullOrWhiteSpace(role))
                .Select(role => role.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (!normalizedRoles.Any(role => ModuleRoles.Contains(role)))
            {
                throw new UnauthorizedAccessException("当前用户无权使用养护任务功能。");
            }

            return normalizedRoles;
        }

        private static bool IsMaintenanceEngineer(IEnumerable<string> roles)
        {
            return roles.Any(role => MaintenanceEngineerRoles.Contains(role));
        }

        private static void EnsureCreatePermission(IEnumerable<string> roles)
        {
            if (!roles.Any(role => ModuleRoles.Contains(role)))
            {
                throw new UnauthorizedAccessException("当前角色不能创建养护任务。");
            }
        }

        private static void EnsureAlarmTransferPermission(IEnumerable<string> roles)
        {
            if (!roles.Any(role => AlarmTransferRoles.Contains(role)))
            {
                throw new UnauthorizedAccessException("当前角色不能将报警转为养护任务。");
            }
        }

        private static void EnsureTaskAccess(MaintenanceTask task, int currentUserId, IEnumerable<string> roles)
        {
            if (IsMaintenanceEngineer(roles) && task.AssignedTo != currentUserId)
            {
                throw new UnauthorizedAccessException("养护工程师只能查看和处理分配给自己的任务。");
            }
        }

        private static void EnsureDeletePermission(IEnumerable<string> roles)
        {
            if (IsMaintenanceEngineer(roles))
            {
                throw new UnauthorizedAccessException("养护工程师不允许删除任务。");
            }
        }

        private static MaintenanceTaskListItemDto ToListItemDto(MaintenanceTask task, IEnumerable<string> roles)
        {
            return new MaintenanceTaskListItemDto
            {
                TaskId = task.TaskId,
                BridgeId = task.BridgeId,
                BridgeName = task.Bridge?.BridgeName ?? string.Empty,
                Title = task.Title,
                Description = task.Description,
                Priority = task.Priority,
                Status = task.Status,
                AssignedTo = task.AssignedTo,
                AssignedUserName = task.AssignedUser?.FullName ?? task.AssignedUser?.Username,
                CreatedBy = task.CreatedBy,
                CreatedByName = task.Creator?.FullName ?? task.Creator?.Username,
                CreatedAt = task.CreatedAt,
                DueDate = task.DueDate,
                CompletedAt = task.CompletedAt,
                CompletionNotes = task.CompletionNotes,
                MaintenanceRecordCount = task.MaintenanceRecords?.Count ?? 0,
                CanDelete = task.Status != "已完成" && !IsMaintenanceEngineer(roles)
            };
        }

        private static MaintenanceTaskDetailDto ToDetailDto(MaintenanceTask task, IEnumerable<string> roles)
        {
            var listItem = ToListItemDto(task, roles);
            return new MaintenanceTaskDetailDto
            {
                TaskId = listItem.TaskId,
                BridgeId = listItem.BridgeId,
                BridgeName = listItem.BridgeName,
                Title = listItem.Title,
                Description = listItem.Description,
                Priority = listItem.Priority,
                Status = listItem.Status,
                AssignedTo = listItem.AssignedTo,
                AssignedUserName = listItem.AssignedUserName,
                CreatedBy = listItem.CreatedBy,
                CreatedByName = listItem.CreatedByName,
                CreatedAt = listItem.CreatedAt,
                DueDate = listItem.DueDate,
                CompletedAt = listItem.CompletedAt,
                CompletionNotes = listItem.CompletionNotes,
                MaintenanceRecordCount = listItem.MaintenanceRecordCount,
                CanDelete = listItem.CanDelete
            };
        }
    }
}
