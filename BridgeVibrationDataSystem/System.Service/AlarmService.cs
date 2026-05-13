using System.Entity.Models;
using System.IRepository;
using System.IService;

namespace System.Service
{
    /// <summary>
    /// 报警服务实现。
    /// </summary>
    public class AlarmService : IAlarmService
    {
        private readonly IAlarmRecordRepository _alarmRepository;

        public AlarmService(IAlarmRecordRepository alarmRepository)
        {
            _alarmRepository = alarmRepository;
        }

        public async Task<IEnumerable<AlarmRecord>> GetAllAlarmsAsync()
        {
            return await _alarmRepository.GetAllAsync();
        }

        public async Task<AlarmRecord?> GetAlarmByIdAsync(int id)
        {
            return await _alarmRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<AlarmRecord>> GetAlarmsByBridgeIdAsync(int bridgeId)
        {
            return await _alarmRepository.GetAlarmsByBridgeIdAsync(bridgeId);
        }

        public async Task<IEnumerable<AlarmRecord>> GetAlarmsBySensorIdAsync(int sensorId)
        {
            return await _alarmRepository.GetAlarmsBySensorIdAsync(sensorId);
        }

        public async Task<AlarmRecord> CreateAlarmAsync(AlarmRecord alarm)
        {
            alarm.AlarmTime = DateTime.Now;
            alarm.IsAcknowledged = false;
            alarm.Resolved = false;

            var createdAlarm = await _alarmRepository.AddAsync(alarm);

            try
            {
                await WriteAlarmLogToFileAsync(createdAlarm);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[报警文件写入失败] {ex.Message}");
            }

            return createdAlarm;
        }

        private static async Task WriteAlarmLogToFileAsync(AlarmRecord alarm)
        {
            var alarmLogPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "alarm_logs");
            if (!Directory.Exists(alarmLogPath))
            {
                Directory.CreateDirectory(alarmLogPath);
            }

            var fileName = $"alarms_{DateTime.Now:yyyyMMdd}.log";
            var filePath = Path.Combine(alarmLogPath, fileName);

            var logContent =
                $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] 报警ID: {alarm.AlarmId}, 桥梁ID: {alarm.BridgeId}, 传感器ID: {alarm.SensorId}, 级别: {alarm.AlarmLevel}, 类型: {alarm.AlarmType}, 值: {alarm.Value}, 阈值: {alarm.Threshold}, 消息: {alarm.Message}{Environment.NewLine}";

            await File.AppendAllTextAsync(filePath, logContent);
            Console.WriteLine($"[报警已写入文件] {filePath}");
        }

        public async Task<bool> AcknowledgeAlarmAsync(int alarmId, int acknowledgedBy)
        {
            return await _alarmRepository.AcknowledgeAlarmAsync(alarmId, acknowledgedBy);
        }

        public async Task<bool> BatchAcknowledgeAlarmsAsync(IEnumerable<int> alarmIds, int acknowledgedBy)
        {
            foreach (var alarmId in alarmIds)
            {
                await _alarmRepository.AcknowledgeAlarmAsync(alarmId, acknowledgedBy);
            }

            return true;
        }

        public async Task<bool> ResolveAlarmAsync(int alarmId, string resolution)
        {
            return await _alarmRepository.ResolveAlarmAsync(alarmId, resolution);
        }

        public async Task<bool> DeleteAlarmAsync(int id)
        {
            return await _alarmRepository.DeleteByIdAsync(id);
        }

        public async Task<AlarmStatistics> GetAlarmStatisticsAsync()
        {
            var allAlarms = await _alarmRepository.GetAllAsync();
            var alarmList = allAlarms.ToList();
            var today = DateTime.Today;

            return new AlarmStatistics
            {
                Total = alarmList.Count,
                Unacknowledged = alarmList.Count(a => !a.IsAcknowledged),
                Acknowledged = alarmList.Count(a => a.IsAcknowledged && !a.Resolved),
                Resolved = alarmList.Count(a => a.Resolved),
                Today = alarmList.Count(a => a.AlarmTime >= today),
                RedLevel = alarmList.Count(a => a.AlarmLevel == "红色"),
                OrangeLevel = alarmList.Count(a => a.AlarmLevel == "橙色"),
                YellowLevel = alarmList.Count(a => a.AlarmLevel == "黄色")
            };
        }

        public async Task<IEnumerable<AlarmRecord>> GetLatestAlarmsAsync(int count)
        {
            return await _alarmRepository.GetLatestAlarmsAsync(count);
        }

        public async Task<List<AlarmRecord>> CheckAndGenerateAlarmsAsync(SensorData sensorData, Sensor sensor, Bridge bridge)
        {
            var generatedAlarms = new List<AlarmRecord>();
            var (alarmLevel, threshold, actualValue) = DetermineAlarmLevel(sensorData, sensor);

            if (alarmLevel == null)
            {
                return generatedAlarms;
            }

            var existingAlarms = await _alarmRepository.GetAlarmsBySensorIdAsync(sensor.SensorId);
            var hasRecentAlarm = existingAlarms
                .Where(a => !a.Resolved && a.AlarmTime > DateTime.Now.AddMinutes(-5))
                .Any(a => a.AlarmLevel == alarmLevel);

            if (hasRecentAlarm)
            {
                return generatedAlarms;
            }

            var sensorTypeDisplayName = GetSensorTypeDisplayName(sensor.SensorType?.TypeName);
            var alarm = new AlarmRecord
            {
                BridgeId = bridge.BridgeId,
                SensorId = sensor.SensorId,
                AlarmLevel = alarmLevel,
                AlarmType = $"{sensorTypeDisplayName}超限",
                Message = $"传感器 {sensor.SensorCode} 在 {sensor.Location} 位置检测到{GetAlarmLevelText(alarmLevel)}{sensorTypeDisplayName}异常",
                Value = actualValue,
                Threshold = threshold,
                Sensor = sensor,
                Bridge = bridge
            };

            var created = await CreateAlarmAsync(alarm);
            generatedAlarms.Add(created);
            Console.WriteLine($"  生成报警: {alarm.AlarmLevel} - {alarm.Message}");
            return generatedAlarms;
        }

        private (string? alarmLevel, decimal? threshold, decimal? actualValue) DetermineAlarmLevel(SensorData data, Sensor sensor)
        {
            var value = GetSensorValue(data, sensor.SensorType?.TypeName);
            if (!value.HasValue)
            {
                return (null, null, null);
            }

            var maxRange = sensor.MaxRange;
            var minRange = sensor.MinRange;

            if (!maxRange.HasValue || maxRange.Value == 0)
            {
                var defaults = GetDefaultThresholds(sensor.SensorType?.TypeName);
                maxRange = defaults.max;
                minRange = defaults.min;
            }

            if (!maxRange.HasValue || maxRange.Value == 0)
            {
                return (null, null, null);
            }

            if (!minRange.HasValue)
            {
                minRange = -maxRange;
            }

            var actualValue = value.Value;

            if (actualValue > maxRange.Value)
            {
                var exceedRatio = actualValue / maxRange.Value;
                if (exceedRatio > 1.5m) return ("红色", maxRange * 1.5m, value);
                if (exceedRatio > 1.2m) return ("橙色", maxRange * 1.2m, value);
                return ("黄色", maxRange, value);
            }

            if (actualValue < minRange.Value)
            {
                var exceedRatio = Math.Abs(actualValue) / Math.Abs(minRange.Value);
                if (exceedRatio > 1.5m) return ("红色", minRange * 1.5m, value);
                if (exceedRatio > 1.2m) return ("橙色", minRange * 1.2m, value);
                return ("黄色", minRange, value);
            }

            return (null, null, null);
        }

        private (decimal? max, decimal? min) GetDefaultThresholds(string? sensorType)
        {
            return sensorType?.ToLowerInvariant() switch
            {
                "vibration" => (0.5m, -0.5m),
                "temperature" => (50m, -20m),
                "humidity" => (85m, 20m),
                "windspeed" => (15m, 0m),
                "pressure" => (1050m, 980m),
                "airpressure" => (1050m, 980m),
                "displacement" => (10m, -10m),
                "strain" => (500m, -500m),
                _ => (null, null)
            };
        }

        private decimal? GetSensorValue(SensorData data, string? sensorType)
        {
            return sensorType?.ToLowerInvariant() switch
            {
                "vibration" => GetMaxAcceleration(data),
                "temperature" => data.ValueFloat1,
                "humidity" => data.ValueFloat1,
                "windspeed" => data.ValueFloat1,
                "pressure" => data.ValueFloat1,
                "airpressure" => data.ValueFloat1,
                "displacement" => data.ValueFloat5,
                "strain" => data.ValueFloat6,
                _ => data.ValueFloat1
            };
        }

        private decimal? GetMaxAcceleration(SensorData data)
        {
            var values = new List<decimal>();
            if (data.ValueFloat1.HasValue) values.Add(Math.Abs(data.ValueFloat1.Value));
            if (data.ValueFloat2.HasValue) values.Add(Math.Abs(data.ValueFloat2.Value));
            if (data.ValueFloat3.HasValue) values.Add(Math.Abs(data.ValueFloat3.Value));
            return values.Count == 0 ? null : values.Max();
        }

        private string GetAlarmLevelText(string? alarmLevel)
        {
            return alarmLevel switch
            {
                "红色" => "严重",
                "橙色" => "中度",
                "黄色" => "轻微",
                _ => "未知"
            };
        }

        private string GetSensorTypeDisplayName(string? sensorType)
        {
            return sensorType?.ToLowerInvariant() switch
            {
                "vibration" => "振动",
                "temperature" => "温度",
                "humidity" => "湿度",
                "windspeed" => "风速",
                "winddirection" => "风向",
                "pressure" => "气压",
                "airpressure" => "气压",
                "displacement" => "位移",
                "strain" => "应变",
                "rainfall" => "雨量",
                "traffic" => "交通流量",
                "trafficflow" => "交通流量",
                "vehiclespeed" => "车速",
                "trafficintensity" => "交通强度",
                null or "" => "传感器",
                _ => sensorType
            };
        }
    }
}
