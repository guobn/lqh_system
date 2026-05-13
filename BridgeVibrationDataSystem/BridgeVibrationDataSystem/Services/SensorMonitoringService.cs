using BridgeVibrationDataSystem.Models.SensorData;
using System.Collections.Concurrent;
using System.Entity.Models;
using System.IService;

namespace BridgeVibrationDataSystem.Services
{
    public class SensorMonitoringService : ISensorMonitoringService
    {
        private static readonly ConcurrentDictionary<int, DateTime> LastPersistRecordTimes = new();
        private static readonly ConcurrentDictionary<int, object> SensorSampleGates = new();

        private readonly ILogger<SensorMonitoringService> _logger;
        private readonly ISensorService _sensorService;
        private readonly ISensorDataService _sensorDataService;
        private readonly IAlarmService _alarmService;
        private readonly RealTimeDataService _realTimeDataService;
        private readonly SensorDataFileLogger _sensorDataFileLogger;

        public SensorMonitoringService(
            ILogger<SensorMonitoringService> logger,
            ISensorService sensorService,
            ISensorDataService sensorDataService,
            IAlarmService alarmService,
            RealTimeDataService realTimeDataService,
            SensorDataFileLogger sensorDataFileLogger)
        {
            _logger = logger;
            _sensorService = sensorService;
            _sensorDataService = sensorDataService;
            _alarmService = alarmService;
            _realTimeDataService = realTimeDataService;
            _sensorDataFileLogger = sensorDataFileLogger;
        }

        public async Task<SensorMonitoringBatchResult> ProcessBatchAsync(
            IReadOnlyList<SensorDataBase> sensorDataList,
            DateTime receivedAt,
            string sourceClientId,
            string? sourceInstanceName)
        {
            var result = new SensorMonitoringBatchResult
            {
                ReceivedCount = sensorDataList.Count
            };

            if (sensorDataList.Count == 0)
            {
                return result;
            }

            var sensorCodeMap = await _sensorService.GetSensorsByCodesAsync(sensorDataList
                .Select(item => item.SensorId)
                .Where(item => !string.IsNullOrWhiteSpace(item)));

            var latestDataMap = await _sensorDataService.GetLatestDataMapAsync(sensorCodeMap.Values.Select(sensor => sensor.SensorId));
            result.MatchedSensorCount = sensorCodeMap.Count;

            var decisions = new List<SensorMonitoringDecision>(sensorDataList.Count);
            var generatedAlarms = new List<AlarmRecord>();

            foreach (var sensorData in sensorDataList)
            {
                sensorCodeMap.TryGetValue(sensorData.SensorId, out var sensor);

                if (sensor == null)
                {
                    var warning = $"未匹配到传感器编码: {sensorData.SensorId}";
                    result.Warnings.Add(warning);
                    decisions.Add(new SensorMonitoringDecision
                    {
                        Source = sensorData,
                        SourceClientId = sourceClientId,
                        SourceInstanceName = sourceInstanceName,
                        WarningMessage = warning,
                        FinalStatus = NormalizeStatus(sensorData.SensorStatus)
                    });
                    continue;
                }

                var dbSensorData = ConvertToDbSensorData(sensorData, sensor.SensorId, receivedAt);
                if (dbSensorData == null)
                {
                    var warning = $"无法转换传感器数据: {sensor.SensorCode}";
                    result.Warnings.Add(warning);
                    decisions.Add(new SensorMonitoringDecision
                    {
                        Source = sensorData,
                        SourceClientId = sourceClientId,
                        SourceInstanceName = sourceInstanceName,
                        Sensor = sensor,
                        WarningMessage = warning,
                        FinalStatus = NormalizeStatus(sensorData.SensorStatus)
                    });
                    continue;
                }

                List<AlarmRecord> alarms;
                try
                {
                    alarms = await _alarmService.CheckAndGenerateAlarmsAsync(dbSensorData, sensor, sensor.Bridge);
                }
                catch (Exception ex)
                {
                    var warning = $"报警判断失败: {sensor.SensorCode} - {ex.Message}";
                    result.Warnings.Add(warning);
                    _logger.LogError(ex, "传感器 {SensorCode} 报警判断失败", sensor.SensorCode);
                    alarms = new List<AlarmRecord>();
                }

                var hasAlarm = alarms.Count > 0;
                if (hasAlarm)
                {
                    generatedAlarms.AddRange(alarms);
                }

                var finalStatus = ResolveFinalStatus(sensorData.SensorStatus, hasAlarm);
                dbSensorData.Status = finalStatus;

                latestDataMap.TryGetValue(sensor.SensorId, out var latestPersistedData);
                var decision = BuildPersistenceDecision(
                    sensorData,
                    sensor,
                    dbSensorData,
                    latestPersistedData,
                    receivedAt,
                    hasAlarm,
                    finalStatus,
                    sourceClientId,
                    sourceInstanceName);

                decisions.Add(decision);
            }

            var sensorDataToPersist = decisions
                .Where(item => item.PersistToDatabase && item.DbData != null)
                .Select(item => item.DbData!)
                .ToList();

            result.PersistedSensorDataCount = await PersistSensorDataAsync(decisions, sensorDataToPersist, result);

            await WriteSensorDataLogsAsync(decisions, receivedAt);

            foreach (var decision in decisions)
            {
                result.RealtimeData.Add(CreateRealtimeSensorData(decision.Source, decision.Sensor, decision.FinalStatus));
            }

            if (result.RealtimeData.Count > 0)
            {
                await _realTimeDataService.BroadcastSensorDataAsync(result.RealtimeData);
            }

            if (generatedAlarms.Count > 0)
            {
                await _realTimeDataService.BroadcastAlarmsAsync(generatedAlarms);
            }

            result.GeneratedAlarmCount = generatedAlarms.Count;

            foreach (var warning in result.Warnings)
            {
                _logger.LogWarning(warning);
            }

            return result;
        }

        private SensorMonitoringDecision BuildPersistenceDecision(
            SensorDataBase sensorData,
            Sensor sensor,
            SensorData dbSensorData,
            SensorData? latestPersistedData,
            DateTime receivedAt,
            bool hasAlarm,
            string finalStatus,
            string sourceClientId,
            string? sourceInstanceName)
        {
            var decision = new SensorMonitoringDecision
            {
                Source = sensorData,
                SourceClientId = sourceClientId,
                SourceInstanceName = sourceInstanceName,
                Sensor = sensor,
                DbData = dbSensorData,
                TriggeredAlarm = hasAlarm,
                FinalStatus = finalStatus
            };

            if (hasAlarm)
            {
                decision.PersistToDatabase = true;
                decision.PersistenceReason = "AlarmTriggered";
                return decision;
            }

            ReserveSampleSlot(decision, latestPersistedData, receivedAt);
            return decision;
        }

        private static void ReserveSampleSlot(
            SensorMonitoringDecision decision,
            SensorData? latestPersistedData,
            DateTime receivedAt)
        {
            var sensorId = decision.Sensor!.SensorId;
            var gate = SensorSampleGates.GetOrAdd(sensorId, _ => new object());

            lock (gate)
            {
                LastPersistRecordTimes.TryGetValue(sensorId, out var cachedPersistTime);
                var lastPersistTime = ResolveLastPersistTime(sensorId, latestPersistedData);
                decision.HadPreviousPersistTime = lastPersistTime.HasValue;
                decision.PreviousPersistTime = lastPersistTime;

                if (!ShouldPersistSample(receivedAt, lastPersistTime))
                {
                    decision.PersistToDatabase = false;
                    var hasInProcessReservation = cachedPersistTime != default &&
                        (!latestPersistedData?.RecordTime.Equals(cachedPersistTime) ?? true);
                    decision.PersistenceReason = hasInProcessReservation ? "SkippedByInProcessGate" : "SampleWindowSkipped";
                    return;
                }

                LastPersistRecordTimes[sensorId] = receivedAt;
                decision.ReservedSampleSlot = true;
                decision.PersistToDatabase = true;
                decision.PersistenceReason = "SampleWindowAccepted";
            }
        }

        private async Task<int> PersistSensorDataAsync(
            List<SensorMonitoringDecision> decisions,
            List<SensorData> sensorDataToPersist,
            SensorMonitoringBatchResult result)
        {
            if (sensorDataToPersist.Count == 0)
            {
                return 0;
            }

            try
            {
                await _sensorDataService.BulkSaveSensorDataAsync(sensorDataToPersist);
                foreach (var decision in decisions.Where(item => item.PersistToDatabase))
                {
                    decision.PersistSucceeded = true;
                }
                return sensorDataToPersist.Count;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "批量保存 SensorData 失败，将回退到单条保存");
                result.Warnings.Add($"批量保存 SensorData 失败，将回退到单条保存: {ex.Message}");
            }

            var savedCount = 0;
            foreach (var sensorData in sensorDataToPersist)
            {
                var matchedDecision = decisions.FirstOrDefault(item => ReferenceEquals(item.DbData, sensorData));
                try
                {
                    await _sensorDataService.SaveSensorDataAsync(sensorData);
                    if (matchedDecision != null)
                    {
                        matchedDecision.PersistSucceeded = true;
                    }
                    savedCount++;
                }
                catch (Exception ex)
                {
                    if (matchedDecision != null)
                    {
                        matchedDecision.PersistSucceeded = false;
                        RollbackSampleReservation(matchedDecision);
                    }

                    result.Warnings.Add($"SensorData 保存失败 SensorId={sensorData.SensorId}: {ex.Message}");
                    _logger.LogError(ex, "SensorData 保存失败 SensorId={SensorId}", sensorData.SensorId);
                }
            }

            return savedCount;
        }

        private static void RollbackSampleReservation(SensorMonitoringDecision decision)
        {
            if (!decision.ReservedSampleSlot || decision.Sensor == null)
            {
                return;
            }

            var sensorId = decision.Sensor.SensorId;
            var gate = SensorSampleGates.GetOrAdd(sensorId, _ => new object());

            lock (gate)
            {
                if (decision.HadPreviousPersistTime && decision.PreviousPersistTime.HasValue)
                {
                    LastPersistRecordTimes[sensorId] = decision.PreviousPersistTime.Value;
                }
                else
                {
                    LastPersistRecordTimes.TryRemove(sensorId, out _);
                }
            }

            decision.PersistenceReason = "PersistFailedRollback";
        }

        private async Task WriteSensorDataLogsAsync(IEnumerable<SensorMonitoringDecision> decisions, DateTime receivedAt)
        {
            var groupedEntries = decisions
                .Select(decision => new SensorDataLogEntry
                {
                    BridgeId = decision.Sensor?.BridgeId ?? 0,
                    SensorId = decision.Sensor?.SensorId,
                    SensorCode = decision.Sensor?.SensorCode ?? decision.Source.SensorId,
                    SourceClientId = decision.SourceClientId,
                    SourceInstanceName = decision.SourceInstanceName,
                    SensorType = decision.Sensor?.SensorType?.TypeName ?? decision.Source.SensorType,
                    SourceTimestamp = decision.Source.Timestamp,
                    ReceivedAt = receivedAt,
                    SourceStatus = decision.Source.SensorStatus,
                    FinalStatus = decision.FinalStatus,
                    TriggeredAlarm = decision.TriggeredAlarm,
                    PersistedToDatabase = decision.PersistSucceeded,
                    PersistenceReason = decision.PersistenceReason ?? "SampleWindowSkipped",
                    WarningMessage = decision.WarningMessage,
                    RawData = decision.Source
                })
                .GroupBy(entry => entry.BridgeId);

            foreach (var group in groupedEntries)
            {
                await _sensorDataFileLogger.WriteSensorDataAsync(group.Key, group.ToList());
            }
        }

        private static bool ShouldPersistSample(DateTime receivedAt, DateTime? lastPersistTime)
        {
            if (!lastPersistTime.HasValue)
            {
                return true;
            }

            return receivedAt - lastPersistTime.Value >= TimeSpan.FromMinutes(1);
        }

        private static DateTime? ResolveLastPersistTime(int sensorId, SensorData? latestPersistedData)
        {
            if (LastPersistRecordTimes.TryGetValue(sensorId, out var cached))
            {
                return cached;
            }

            if (latestPersistedData != null)
            {
                LastPersistRecordTimes.TryAdd(sensorId, latestPersistedData.RecordTime);
                return latestPersistedData.RecordTime;
            }

            return null;
        }

        private static string ResolveFinalStatus(string sourceStatus, bool hasAlarm)
        {
            if (hasAlarm)
            {
                return "ALARM";
            }

            return NormalizeStatus(sourceStatus);
        }

        private static string NormalizeStatus(string? sourceStatus)
        {
            return sourceStatus?.Trim().ToUpperInvariant() switch
            {
                "ALARM" => "ALARM",
                "CRITICAL" => "ALARM",
                "ERROR" => "ALARM",
                "WARNING" => "WARNING",
                _ => "NORMAL"
            };
        }

        private static SensorData? ConvertToDbSensorData(SensorDataBase sensorData, int sensorId, DateTime receivedAt)
        {
            var dbData = new SensorData
            {
                SensorId = sensorId,
                RecordTime = receivedAt,
                Status = NormalizeStatus(sensorData.SensorStatus)
            };

            switch (sensorData)
            {
                case TemperatureSensorData temp:
                    dbData.ValueFloat1 = (decimal?)temp.Temperature;
                    break;
                case HumiditySensorData humidity:
                    dbData.ValueFloat1 = (decimal?)humidity.Humidity;
                    break;
                case WindSpeedSensorData wind:
                    dbData.ValueFloat1 = (decimal?)wind.WindSpeed;
                    dbData.ValueFloat2 = (decimal?)wind.WindDirection;
                    break;
                case PressureSensorData pressure:
                    dbData.ValueFloat1 = (decimal?)pressure.Pressure;
                    break;
                case VibrationSensorData vibration:
                    dbData.ValueFloat1 = (decimal?)vibration.AccelerationX;
                    dbData.ValueFloat2 = (decimal?)vibration.AccelerationY;
                    dbData.ValueFloat3 = (decimal?)vibration.AccelerationZ;
                    dbData.ValueFloat4 = (decimal?)vibration.Frequency;
                    dbData.ValueFloat5 = (decimal?)vibration.Displacement;
                    dbData.ValueFloat6 = (decimal?)vibration.Strain;
                    break;
                case TrafficSensorData traffic:
                    dbData.ValueInt1 = traffic.VehicleCount;
                    dbData.ValueFloat1 = (decimal?)traffic.AverageSpeed;
                    dbData.ValueFloat2 = traffic.TrafficIntensity;
                    break;
                case DisplacementSensorData displacement:
                    dbData.ValueFloat5 = (decimal?)displacement.Displacement;
                    break;
                case StrainSensorData strain:
                    dbData.ValueFloat6 = (decimal?)strain.Strain;
                    break;
                case RainfallSensorData rainfall:
                    dbData.ValueFloat1 = (decimal?)rainfall.Rainfall;
                    break;
                default:
                    return null;
            }

            return dbData;
        }

        private static RealtimeSensorData CreateRealtimeSensorData(SensorDataBase sensorData, Sensor? sensor, string finalStatus)
        {
            var realtimeData = new RealtimeSensorData
            {
                SensorId = sensor?.SensorId ?? 0,
                SensorCode = sensor?.SensorCode ?? sensorData.SensorId,
                SensorName = sensor?.SensorCode ?? sensorData.SensorId,
                SensorType = sensor?.SensorType?.TypeName ?? sensorData.SensorType,
                Location = sensor?.Location ?? "未知位置",
                Status = finalStatus,
                RecordTime = sensorData.Timestamp,
                BridgeId = sensor?.BridgeId,
                Threshold = sensor?.MaxRange,
                Unit = sensor?.SensorType?.Unit
            };

            switch (sensorData)
            {
                case TemperatureSensorData temp:
                    realtimeData.ValueFloat1 = (decimal?)temp.Temperature;
                    realtimeData.Unit ??= "°C";
                    break;
                case HumiditySensorData humidity:
                    realtimeData.ValueFloat1 = (decimal?)humidity.Humidity;
                    realtimeData.Unit ??= "%";
                    break;
                case WindSpeedSensorData wind:
                    realtimeData.ValueFloat1 = (decimal?)wind.WindSpeed;
                    realtimeData.ValueFloat2 = (decimal?)wind.WindDirection;
                    realtimeData.Unit ??= "m/s";
                    break;
                case PressureSensorData pressure:
                    realtimeData.ValueFloat1 = (decimal?)pressure.Pressure;
                    realtimeData.Unit ??= "hPa";
                    break;
                case VibrationSensorData vibration:
                    realtimeData.ValueFloat1 = (decimal?)vibration.AccelerationX;
                    realtimeData.ValueFloat2 = (decimal?)vibration.AccelerationY;
                    realtimeData.ValueFloat3 = (decimal?)vibration.AccelerationZ;
                    realtimeData.ValueFloat4 = (decimal?)vibration.Frequency;
                    realtimeData.Unit ??= "g";
                    break;
                case TrafficSensorData traffic:
                    realtimeData.ValueInt1 = traffic.VehicleCount;
                    realtimeData.ValueFloat1 = (decimal?)traffic.AverageSpeed;
                    realtimeData.ValueFloat2 = traffic.TrafficIntensity;
                    realtimeData.Unit ??= "辆/分";
                    break;
                case DisplacementSensorData displacement:
                    realtimeData.ValueFloat1 = (decimal?)displacement.Displacement;
                    realtimeData.Unit ??= "mm";
                    break;
                case StrainSensorData strain:
                    realtimeData.ValueFloat1 = (decimal?)strain.Strain;
                    realtimeData.Unit ??= "με";
                    break;
                case RainfallSensorData rainfall:
                    realtimeData.ValueFloat1 = (decimal?)rainfall.Rainfall;
                    realtimeData.Unit ??= "mm/h";
                    break;
            }

            return realtimeData;
        }
    }

    internal class SensorMonitoringDecision
    {
        public SensorDataBase Source { get; set; } = null!;
        public string SourceClientId { get; set; } = string.Empty;
        public string? SourceInstanceName { get; set; }
        public Sensor? Sensor { get; set; }
        public SensorData? DbData { get; set; }
        public bool PersistToDatabase { get; set; }
        public bool PersistSucceeded { get; set; }
        public bool TriggeredAlarm { get; set; }
        public bool ReservedSampleSlot { get; set; }
        public bool HadPreviousPersistTime { get; set; }
        public DateTime? PreviousPersistTime { get; set; }
        public string FinalStatus { get; set; } = "NORMAL";
        public string? PersistenceReason { get; set; }
        public string? WarningMessage { get; set; }
    }
}
