using BridgeVibrationDataSystem.Hubs;
using Microsoft.AspNetCore.SignalR;
using System.IService;
using System.Entity.Models;

namespace BridgeVibrationDataSystem.Services
{
    /// <summary>
    /// 实时数据服务
    /// 负责将传感器数据推送到前端
    /// </summary>
    public class RealTimeDataService
    {
        private readonly ILogger<RealTimeDataService> _logger;
        private readonly IHubContext<SensorDataHub> _hubContext;
        private readonly IServiceProvider _serviceProvider;

        public RealTimeDataService(
            ILogger<RealTimeDataService> logger,
            IHubContext<SensorDataHub> hubContext,
            IServiceProvider serviceProvider)
        {
            _logger = logger;
            _hubContext = hubContext;
            _serviceProvider = serviceProvider;
        }

        /// <summary>
        /// 广播传感器数据到所有订阅的客户端
        /// </summary>
        public async Task BroadcastSensorDataAsync(IEnumerable<RealtimeSensorData> sensorDataList)
        {
            try
            {
                // 发送到所有订阅的客户端（AllSensors组）
                await _hubContext.Clients.Group("AllSensors")
                    .SendAsync("SensorDataUpdate", sensorDataList);

                // 同时发送到每个桥梁对应的组
                var groupedByBridge = sensorDataList
                    .GroupBy(s => s.BridgeId)
                    .ToList();

                foreach (var group in groupedByBridge)
                {
                    var bridgeId = group.Key;
                    var groupName = $"Bridge_{bridgeId}";
                    await _hubContext.Clients.Group(groupName)
                        .SendAsync("SensorDataUpdate", group.ToList());
                }

                _logger.LogInformation("广播了 {Count} 条传感器数据到 AllSensors 和 {BridgeCount} 个桥梁组", 
                    sensorDataList.Count(), groupedByBridge.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "广播传感器数据失败");
            }
        }

        /// <summary>
        /// 广播单个传感器数据
        /// </summary>
        public async Task BroadcastSingleSensorDataAsync(RealtimeSensorData sensorData)
        {
            try
            {
                await _hubContext.Clients.Group("AllSensors")
                    .SendAsync("SingleSensorUpdate", sensorData);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "广播单条传感器数据失败");
            }
        }

        /// <summary>
        /// 广播报警信息
        /// </summary>
        public async Task BroadcastAlarmAsync(object alarmData)
        {
            try
            {
                await _hubContext.Clients.Group("AllSensors")
                    .SendAsync("AlarmTriggered", alarmData);

                _logger.LogInformation("广播报警信息: {Alarm}", alarmData);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "广播报警信息失败");
            }
        }

        /// <summary>
        /// 批量广播报警信息
        /// </summary>
        public async Task BroadcastAlarmsAsync(List<AlarmRecord> alarms)
        {
            try
            {
                await _hubContext.Clients.Group("AllSensors")
                    .SendAsync("AlarmsTriggered", alarms);

                _logger.LogInformation("批量广播 {Count} 条报警信息", alarms.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "批量广播报警信息失败");
            }
        }

        /// <summary>
        /// 广播系统状态
        /// </summary>
        public async Task BroadcastSystemStatusAsync(object status)
        {
            try
            {
                await _hubContext.Clients.All
                    .SendAsync("SystemStatusUpdate", status);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "广播系统状态失败");
            }
        }

        /// <summary>
        /// 获取并广播最新的实时数据
        /// </summary>
        public async Task FetchAndBroadcastRealtimeDataAsync(int? bridgeId = null)
        {
            try
            {
                // 创建作用域来获取Scoped服务
                using var scope = _serviceProvider.CreateScope();
                var sensorDataService = scope.ServiceProvider.GetRequiredService<ISensorDataService>();

                var realtimeData = await sensorDataService.GetRealtimeDataAsync(bridgeId);
                await BroadcastSensorDataAsync(realtimeData);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取并广播实时数据失败");
            }
        }
    }
}
