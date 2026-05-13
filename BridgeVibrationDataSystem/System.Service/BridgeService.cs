using Microsoft.EntityFrameworkCore;
using System.Entity.Models;
using System.EntityFrameworkCore;
using System.IRepository;
using System.IService;

namespace System.Service
{
    public class BridgeService : IBridgeService
    {
        private static readonly HashSet<string> PendingTaskStatuses = new(StringComparer.OrdinalIgnoreCase)
        {
            "待处理",
            "处理中"
        };

        private readonly IBridgeRepository _bridgeRepository;
        private readonly ISensorRepository _sensorRepository;
        private readonly IAlarmRecordRepository _alarmRepository;
        private readonly BridgeDbContext _dbContext;

        public BridgeService(
            IBridgeRepository bridgeRepository,
            ISensorRepository sensorRepository,
            IAlarmRecordRepository alarmRepository,
            BridgeDbContext dbContext)
        {
            _bridgeRepository = bridgeRepository;
            _sensorRepository = sensorRepository;
            _alarmRepository = alarmRepository;
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Bridge>> GetAllBridgesAsync()
        {
            return await _bridgeRepository.GetAllAsync();
        }

        public async Task<Bridge?> GetBridgeByIdAsync(int id)
        {
            return await _bridgeRepository.GetByIdAsync(id);
        }

        public async Task<Bridge?> GetBridgeWithSensorsAsync(int bridgeId)
        {
            return await _bridgeRepository.GetBridgeWithSensorsAsync(bridgeId);
        }

        public async Task<Bridge> CreateBridgeAsync(Bridge bridge)
        {
            bridge.CreatedAt = DateTime.Now;
            return await _bridgeRepository.AddAsync(bridge);
        }

        public async Task<bool> UpdateBridgeAsync(Bridge bridge)
        {
            var existing = await _bridgeRepository.GetByIdAsync(bridge.BridgeId);
            if (existing == null)
            {
                return false;
            }

            existing.BridgeName = bridge.BridgeName;
            existing.Location = bridge.Location;
            existing.BridgeType = bridge.BridgeType;
            existing.Length = bridge.Length;
            existing.Width = bridge.Width;
            existing.Description = bridge.Description;
            existing.ConstructionYear = bridge.ConstructionYear;
            existing.UpdatedAt = DateTime.Now;

            await _bridgeRepository.UpdateAsync(existing);
            return true;
        }

        public async Task<bool> DeleteBridgeAsync(int id)
        {
            return await _bridgeRepository.DeleteByIdAsync(id);
        }

        public async Task<BridgeStatistics> GetBridgeStatisticsAsync(int bridgeId)
        {
            var bridge = await _bridgeRepository.GetBridgeWithSensorsAsync(bridgeId);
            if (bridge == null)
            {
                throw new Exception("桥梁不存在。");
            }

            var sensors = bridge.Sensors.ToList();
            var today = DateTime.Today;
            var alarms = await _alarmRepository.GetAlarmsByBridgeIdAsync(bridgeId);
            var todayAlarms = alarms.Where(item => item.AlarmTime >= today).ToList();
            var unacknowledgedAlarms = alarms.Where(item => !item.IsAcknowledged).ToList();

            decimal healthIndex = 100;
            if (sensors.Any())
            {
                var faultCount = sensors.Count(item => string.Equals(item.Status, "Fault", StringComparison.OrdinalIgnoreCase));
                var offlineCount = sensors.Count(item => string.Equals(item.Status, "Inactive", StringComparison.OrdinalIgnoreCase));
                healthIndex = Math.Max(0, 100 - faultCount * 10 - offlineCount * 5);
            }

            return new BridgeStatistics
            {
                BridgeId = bridge.BridgeId,
                BridgeName = bridge.BridgeName,
                TotalSensors = sensors.Count,
                OnlineSensors = sensors.Count(item => string.Equals(item.Status, "Active", StringComparison.OrdinalIgnoreCase)),
                OfflineSensors = sensors.Count(item => string.Equals(item.Status, "Inactive", StringComparison.OrdinalIgnoreCase)),
                FaultSensors = sensors.Count(item => string.Equals(item.Status, "Fault", StringComparison.OrdinalIgnoreCase)),
                TodayAlarms = todayAlarms.Count,
                UnacknowledgedAlarms = unacknowledgedAlarms.Count,
                HealthIndex = healthIndex
            };
        }

        public async Task<IEnumerable<Bridge>> SearchBridgesAsync(string keyword)
        {
            return await _bridgeRepository.SearchByNameAsync(keyword);
        }

        public async Task<BridgeOverviewDto> GetBridgeOverviewAsync(int bridgeId, IEnumerable<string> currentRoles)
        {
            var bridge = await _dbContext.Set<Bridge>()
                .Include(item => item.Sensors)
                    .ThenInclude(sensor => sensor.SensorType)
                .FirstOrDefaultAsync(item => item.BridgeId == bridgeId);

            if (bridge == null)
            {
                throw new KeyNotFoundException("桥梁不存在。");
            }

            var sensorIds = bridge.Sensors.Select(sensor => sensor.SensorId).ToList();
            var today = DateTime.Today;

            var latestRecordTime = sensorIds.Count == 0
                ? null
                : await _dbContext.Set<SensorData>()
                    .Where(item => sensorIds.Contains(item.SensorId))
                    .MaxAsync(item => (DateTime?)item.RecordTime);

            var alarms = await _dbContext.Set<AlarmRecord>()
                .Where(item => item.BridgeId == bridgeId)
                .OrderByDescending(item => item.AlarmTime)
                .ToListAsync();

            var tasks = await _dbContext.Set<MaintenanceTask>()
                .Include(item => item.AssignedUser)
                .Where(item => item.BridgeId == bridgeId)
                .OrderByDescending(item => item.CreatedAt)
                .ToListAsync();

            var analyses = await _dbContext.Set<BridgeAnalysisData>()
                .Include(item => item.AnalysisType)
                .Where(item => item.BridgeId == bridgeId)
                .OrderByDescending(item => item.AnalysisTime)
                .ToListAsync();

            var records = await _dbContext.Set<MaintenanceRecord>()
                .Where(item => item.BridgeId == bridgeId)
                .OrderByDescending(item => item.MaintenanceDate)
                .ToListAsync();

            return new BridgeOverviewDto
            {
                BridgeInfo = new BridgeOverviewBridgeInfoDto
                {
                    BridgeId = bridge.BridgeId,
                    BridgeName = bridge.BridgeName,
                    Location = bridge.Location,
                    BridgeType = bridge.BridgeType,
                    ConstructionYear = bridge.ConstructionYear,
                    Length = bridge.Length,
                    Width = bridge.Width,
                    Description = bridge.Description
                },
                SensorSummary = new BridgeOverviewSensorSummaryDto
                {
                    TotalSensors = bridge.Sensors.Count,
                    OnlineSensors = bridge.Sensors.Count(item => string.Equals(item.Status, "Active", StringComparison.OrdinalIgnoreCase)),
                    OfflineSensors = bridge.Sensors.Count(item => string.Equals(item.Status, "Inactive", StringComparison.OrdinalIgnoreCase)),
                    FaultSensors = bridge.Sensors.Count(item => string.Equals(item.Status, "Fault", StringComparison.OrdinalIgnoreCase)),
                    LatestRecordTime = latestRecordTime
                },
                AlarmSummary = new BridgeOverviewAlarmSummaryDto
                {
                    UnacknowledgedCount = alarms.Count(item => !item.IsAcknowledged),
                    TodayAlarmCount = alarms.Count(item => item.AlarmTime >= today),
                    LatestAlarms = alarms.Take(5).Select(item => new BridgeOverviewAlarmItemDto
                    {
                        AlarmId = item.AlarmId,
                        AlarmTime = item.AlarmTime,
                        AlarmType = item.AlarmType,
                        AlarmLevel = item.AlarmLevel,
                        Message = item.Message,
                        IsAcknowledged = item.IsAcknowledged
                    }).ToList()
                },
                TaskSummary = new BridgeOverviewTaskSummaryDto
                {
                    PendingTaskCount = tasks.Count(item => string.Equals(item.Status, "待处理", StringComparison.OrdinalIgnoreCase)),
                    ProcessingTaskCount = tasks.Count(item => string.Equals(item.Status, "处理中", StringComparison.OrdinalIgnoreCase)),
                    CompletedTaskCount = tasks.Count(item => string.Equals(item.Status, "已完成", StringComparison.OrdinalIgnoreCase)),
                    PendingTasks = tasks
                        .Where(item => PendingTaskStatuses.Contains(item.Status))
                        .Take(5)
                        .Select(item => new BridgeOverviewTaskItemDto
                        {
                            TaskId = item.TaskId,
                            Title = item.Title,
                            Priority = item.Priority,
                            Status = item.Status,
                            AssignedUserName = item.AssignedUser?.FullName ?? item.AssignedUser?.Username,
                            CreatedAt = item.CreatedAt,
                            DueDate = item.DueDate
                        })
                        .ToList()
                },
                AnalysisAndMaintenance = new BridgeOverviewAnalysisMaintenanceDto
                {
                    LatestAnalysis = analyses.Select(ToAnalysisItemDto).FirstOrDefault(),
                    RecentAnalysisList = analyses.Take(5).Select(ToAnalysisItemDto).ToList(),
                    RecentMaintenanceRecords = records.Take(5).Select(item => new BridgeOverviewMaintenanceRecordItemDto
                    {
                        RecordId = item.RecordId,
                        TaskId = item.TaskId,
                        MaintenanceDate = item.MaintenanceDate,
                        MaintenanceType = item.MaintenanceType,
                        Description = item.Description,
                        PerformedBy = item.PerformedBy,
                        Cost = item.Cost
                    }).ToList()
                },
                SensorList = bridge.Sensors
                    .OrderBy(item => item.SensorId)
                    .Select(item => new BridgeOverviewSensorItemDto
                    {
                        SensorId = item.SensorId,
                        SensorCode = item.SensorCode,
                        SensorTypeName = item.SensorType?.TypeName,
                        Location = item.Location,
                        Status = item.Status
                    })
                    .ToList()
            };
        }

        private static BridgeOverviewAnalysisItemDto ToAnalysisItemDto(BridgeAnalysisData item)
        {
            return new BridgeOverviewAnalysisItemDto
            {
                AnalysisId = item.AnalysisId,
                AnalysisTypeName = item.AnalysisType?.TypeName,
                AnalysisTime = item.AnalysisTime,
                HealthIndex = item.HealthIndex,
                FrequencyScore = item.FrequencyScore,
                StrainScore = item.StrainScore,
                DisplacementScore = item.DisplacementScore,
                AccelerationScore = item.AccelerationScore,
                WindScore = item.WindScore,
                TrafficScore = item.TrafficScore
            };
        }
    }
}
