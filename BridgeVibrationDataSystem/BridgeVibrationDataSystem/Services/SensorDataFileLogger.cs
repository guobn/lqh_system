using System.Text.Json;
using BridgeVibrationDataSystem.Models.SensorData;

namespace BridgeVibrationDataSystem.Services
{
    /// <summary>
    /// 传感器数据文件日志服务。
    /// </summary>
    public class SensorDataFileLogger
    {
        private readonly string _logDirectory;
        private readonly ILogger<SensorDataFileLogger> _logger;
        private readonly object _lockObject = new();

        public SensorDataFileLogger(ILogger<SensorDataFileLogger> logger)
        {
            _logger = logger;
            _logDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs", "sensorData");

            if (!Directory.Exists(_logDirectory))
            {
                Directory.CreateDirectory(_logDirectory);
            }
        }

        public Task WriteSensorDataAsync(int bridgeId, List<SensorDataBase> sensorDataList)
        {
            var fallbackEntries = sensorDataList.Select(data => new SensorDataLogEntry
            {
                BridgeId = bridgeId,
                SensorCode = data.SensorId,
                SensorType = data.SensorType,
                SourceTimestamp = data.Timestamp,
                ReceivedAt = DateTime.Now,
                SourceStatus = data.SensorStatus,
                FinalStatus = data.SensorStatus,
                PersistedToDatabase = false,
                TriggeredAlarm = false,
                PersistenceReason = "RawOnly",
                SourceClientId = "unknown",
                RawData = data
            }).ToList();

            return WriteSensorDataAsync(bridgeId, fallbackEntries);
        }

        public async Task WriteSensorDataAsync(int bridgeId, List<SensorDataLogEntry> logEntries)
        {
            if (logEntries == null || logEntries.Count == 0)
            {
                return;
            }

            try
            {
                var dateStr = DateTime.Now.ToString("yyyyMMdd");
                var fileName = $"bridge_{bridgeId}_{dateStr}.log";
                var filePath = Path.Combine(_logDirectory, fileName);

                var jsonLines = logEntries.Select(entry => JsonSerializer.Serialize(entry, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    WriteIndented = false
                }));

                var content = string.Join(Environment.NewLine, jsonLines) + Environment.NewLine;
                lock (_lockObject)
                {
                    File.AppendAllText(filePath, content);
                }

                _logger.LogDebug("已写入 {Count} 条传感器日志到文件 {FilePath}", logEntries.Count, filePath);
                await Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "写入传感器数据文件日志失败");
            }
        }

        public List<string> GetLogFiles()
        {
            if (!Directory.Exists(_logDirectory))
            {
                return new List<string>();
            }

            return Directory.GetFiles(_logDirectory, "*.log")
                .OrderByDescending(f => f)
                .ToList();
        }

        public async Task<List<T>> ReadLogFileAsync<T>(string filePath) where T : class
        {
            var results = new List<T>();
            if (!File.Exists(filePath))
            {
                return results;
            }

            try
            {
                var lines = await File.ReadAllLinesAsync(filePath);
                foreach (var line in lines.Where(line => !string.IsNullOrWhiteSpace(line)))
                {
                    try
                    {
                        var entry = JsonSerializer.Deserialize<T>(line, new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });

                        if (entry != null)
                        {
                            results.Add(entry);
                        }
                    }
                    catch (JsonException)
                    {
                        // ignore malformed line
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "读取日志文件失败: {FilePath}", filePath);
            }

            return results;
        }

        public void CleanOldLogs(int daysToKeep = 7)
        {
            try
            {
                if (!Directory.Exists(_logDirectory))
                {
                    return;
                }

                var cutoffDate = DateTime.Now.AddDays(-daysToKeep);
                foreach (var file in Directory.GetFiles(_logDirectory, "*.log"))
                {
                    var fileInfo = new FileInfo(file);
                    if (fileInfo.CreationTime < cutoffDate)
                    {
                        File.Delete(file);
                        _logger.LogInformation("已删除旧日志文件: {FilePath}", file);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "清理传感器日志失败");
            }
        }
    }

    public class SensorDataLogEntry
    {
        public int BridgeId { get; set; }
        public string SensorCode { get; set; } = string.Empty;
        public int? SensorId { get; set; }
        public string SourceClientId { get; set; } = string.Empty;
        public string? SourceInstanceName { get; set; }
        public string SensorType { get; set; } = string.Empty;
        public DateTime SourceTimestamp { get; set; }
        public DateTime ReceivedAt { get; set; }
        public string SourceStatus { get; set; } = string.Empty;
        public string FinalStatus { get; set; } = string.Empty;
        public bool TriggeredAlarm { get; set; }
        public bool PersistedToDatabase { get; set; }
        public string PersistenceReason { get; set; } = string.Empty;
        public string? WarningMessage { get; set; }
        public object? RawData { get; set; }
    }
}
