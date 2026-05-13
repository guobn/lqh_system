using Microsoft.EntityFrameworkCore;
using System.Entity.Models;
using System.EntityFrameworkCore;
using System.IService;

namespace System.Service
{
    public class StatisticsService : IStatisticsService
    {
        private static readonly string[] PendingStatuses = { "待处理" };
        private static readonly string[] ProcessingStatuses = { "处理中" };
        private static readonly string[] CompletedStatuses = { "已完成" };

        private readonly BridgeDbContext _dbContext;

        public StatisticsService(BridgeDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<AlarmTaskStatisticsDto> GetAlarmTaskStatisticsAsync(AlarmTaskStatisticsQueryRequest request)
        {
            var (startDate, endDate) = NormalizeDateRange(request.StartDate, request.EndDate);

            var bridgeQuery = _dbContext.Set<Bridge>().AsQueryable();
            Bridge? bridge;

            if (request.BridgeId.HasValue)
            {
                bridge = await bridgeQuery.FirstOrDefaultAsync(item => item.BridgeId == request.BridgeId.Value);
                if (bridge == null)
                {
                    throw new KeyNotFoundException("桥梁不存在。");
                }
            }
            else
            {
                bridge = await bridgeQuery.OrderBy(item => item.BridgeId).FirstOrDefaultAsync();
                if (bridge == null)
                {
                    throw new KeyNotFoundException("当前没有可用桥梁。");
                }
            }

            User? assignedUser = null;
            if (request.AssignedTo.HasValue)
            {
                assignedUser = await _dbContext.Set<User>().FirstOrDefaultAsync(item => item.UserId == request.AssignedTo.Value);
                if (assignedUser == null)
                {
                    throw new KeyNotFoundException("负责人不存在。");
                }
            }

            var alarmBaseQuery = _dbContext.Set<AlarmRecord>()
                .Where(item => item.BridgeId == bridge.BridgeId);

            var alarmRangeQuery = alarmBaseQuery
                .Where(item => item.AlarmTime >= startDate && item.AlarmTime <= endDate);

            var taskBaseQuery = _dbContext.Set<MaintenanceTask>()
                .Include(item => item.AssignedUser)
                .Where(item => item.BridgeId == bridge.BridgeId);

            if (request.AssignedTo.HasValue)
            {
                taskBaseQuery = taskBaseQuery.Where(item => item.AssignedTo == request.AssignedTo.Value);
            }

            var taskRangeQuery = taskBaseQuery
                .Where(item => item.CreatedAt >= startDate && item.CreatedAt <= endDate);

            var alarmList = await alarmRangeQuery.ToListAsync();
            var taskList = await taskRangeQuery.ToListAsync();

            var trendDates = BuildTrendDates(startDate, endDate);
            var trendDateMap = trendDates.ToDictionary(item => item, item => item.ToString("yyyy-MM-dd"));
            var trendDateStrings = trendDates.Select(item => trendDateMap[item]).ToList();

            var alarmCreatedMap = alarmList
                .GroupBy(item => item.AlarmTime.Date)
                .ToDictionary(item => item.Key, item => item.Count());

            var alarmAcknowledgedMap = alarmList
                .Where(item => item.IsAcknowledged && item.AcknowledgedTime.HasValue)
                .GroupBy(item => item.AcknowledgedTime!.Value.Date)
                .ToDictionary(item => item.Key, item => item.Count());

            var taskCreatedMap = taskList
                .GroupBy(item => item.CreatedAt.Date)
                .ToDictionary(item => item.Key, item => item.Count());

            var taskCompletedMap = await taskBaseQuery
                .Where(item => item.CompletedAt.HasValue && item.CompletedAt.Value >= startDate && item.CompletedAt.Value <= endDate)
                .GroupBy(item => item.CompletedAt!.Value.Date)
                .Select(item => new { Date = item.Key, Count = item.Count() })
                .ToListAsync();

            var taskCompletedLookup = taskCompletedMap.ToDictionary(item => item.Date, item => item.Count);

            var ownerTaskQuery = _dbContext.Set<MaintenanceTask>()
                .Include(item => item.AssignedUser)
                .Where(item => item.BridgeId == bridge.BridgeId && item.CreatedAt >= startDate && item.CreatedAt <= endDate);

            if (request.AssignedTo.HasValue)
            {
                ownerTaskQuery = ownerTaskQuery.Where(item => item.AssignedTo == request.AssignedTo.Value);
            }

            var ownerTaskList = await ownerTaskQuery.ToListAsync();

            var now = DateTime.Now;

            return new AlarmTaskStatisticsDto
            {
                FilterInfo = new AlarmTaskStatisticsFilterInfoDto
                {
                    BridgeId = bridge.BridgeId,
                    BridgeName = bridge.BridgeName,
                    StartDate = startDate,
                    EndDate = endDate,
                    AssignedTo = request.AssignedTo,
                    AssignedUserName = assignedUser?.FullName ?? assignedUser?.Username
                },
                AlarmSummary = new AlarmTaskStatisticsAlarmSummaryDto
                {
                    Total = alarmList.Count,
                    Unacknowledged = alarmList.Count(item => !item.IsAcknowledged),
                    Acknowledged = alarmList.Count(item => item.IsAcknowledged),
                    Resolved = alarmList.Count(item => item.Resolved),
                    TodayCount = alarmList.Count(item => item.AlarmTime.Date == DateTime.Today),
                    RedLevel = alarmList.Count(item => item.AlarmLevel == "红色"),
                    OrangeLevel = alarmList.Count(item => item.AlarmLevel == "橙色"),
                    YellowLevel = alarmList.Count(item => item.AlarmLevel == "黄色")
                },
                TaskSummary = new AlarmTaskStatisticsTaskSummaryDto
                {
                    Total = taskList.Count,
                    PendingCount = taskList.Count(item => PendingStatuses.Contains(item.Status)),
                    ProcessingCount = taskList.Count(item => ProcessingStatuses.Contains(item.Status)),
                    CompletedCount = taskList.Count(item => CompletedStatuses.Contains(item.Status)),
                    OverdueCount = taskList.Count(item =>
                        item.DueDate.HasValue &&
                        item.DueDate.Value < now &&
                        !CompletedStatuses.Contains(item.Status))
                },
                Trend = new AlarmTaskStatisticsTrendDto
                {
                    Dates = trendDateStrings,
                    AlarmCreatedSeries = trendDates.Select(item => alarmCreatedMap.TryGetValue(item, out var count) ? count : 0).ToList(),
                    AlarmAcknowledgedSeries = trendDates.Select(item => alarmAcknowledgedMap.TryGetValue(item, out var count) ? count : 0).ToList(),
                    TaskCreatedSeries = trendDates.Select(item => taskCreatedMap.TryGetValue(item, out var count) ? count : 0).ToList(),
                    TaskCompletedSeries = trendDates.Select(item => taskCompletedLookup.TryGetValue(item, out var count) ? count : 0).ToList()
                },
                TaskByOwner = ownerTaskList
                    .GroupBy(item => new
                    {
                        item.AssignedTo,
                        Name = item.AssignedUser != null
                            ? item.AssignedUser.FullName ?? item.AssignedUser.Username
                            : "未分配"
                    })
                    .Select(item => new AlarmTaskStatisticsOwnerItemDto
                    {
                        AssignedTo = item.Key.AssignedTo,
                        AssignedUserName = item.Key.Name,
                        PendingCount = item.Count(task => PendingStatuses.Contains(task.Status)),
                        ProcessingCount = item.Count(task => ProcessingStatuses.Contains(task.Status)),
                        CompletedCount = item.Count(task => CompletedStatuses.Contains(task.Status)),
                        TotalCount = item.Count()
                    })
                    .OrderByDescending(item => item.TotalCount)
                    .ThenBy(item => item.AssignedUserName)
                    .ToList()
            };
        }

        private static (DateTime StartDate, DateTime EndDate) NormalizeDateRange(DateTime? startDate, DateTime? endDate)
        {
            var end = (endDate ?? DateTime.Today).Date.AddDays(1).AddTicks(-1);
            var start = (startDate ?? DateTime.Today.AddDays(-6)).Date;

            if (start > end)
            {
                throw new InvalidOperationException("开始时间不能晚于结束时间。");
            }

            return (start, end);
        }

        private static List<DateTime> BuildTrendDates(DateTime startDate, DateTime endDate)
        {
            var dates = new List<DateTime>();
            var cursor = startDate.Date;
            var end = endDate.Date;

            while (cursor <= end)
            {
                dates.Add(cursor);
                cursor = cursor.AddDays(1);
            }

            return dates;
        }
    }
}
