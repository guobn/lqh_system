using Microsoft.AspNetCore.SignalR;
using System.IService;

namespace BridgeVibrationDataSystem.Hubs
{
    /// <summary>
    /// 传感器数据实时推送Hub
    /// </summary>
    public class SensorDataHub : Hub
    {
        private readonly ILogger<SensorDataHub> _logger;
        private readonly ISensorService _sensorService;

        public SensorDataHub(
            ILogger<SensorDataHub> logger,
            ISensorService sensorService)
        {
            _logger = logger;
            _sensorService = sensorService;
        }

        /// <summary>
        /// 客户端连接时调用
        /// </summary>
        public override async Task OnConnectedAsync()
        {
            _logger.LogInformation("客户端连接: {ConnectionId}", Context.ConnectionId);
            await Clients.Caller.SendAsync("Connected", $"已连接到服务器，ConnectionId: {Context.ConnectionId}");
            await base.OnConnectedAsync();
        }

        /// <summary>
        /// 客户端断开连接时调用
        /// </summary>
        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            _logger.LogInformation("客户端断开连接: {ConnectionId}", Context.ConnectionId);
            if (exception != null)
            {
                _logger.LogError(exception, "客户端断开连接时发生错误");
            }
            await base.OnDisconnectedAsync(exception);
        }

        /// <summary>
        /// 订阅指定桥梁的传感器数据
        /// </summary>
        public async Task SubscribeBridge(int bridgeId)
        {
            var groupName = $"Bridge_{bridgeId}";
            await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
            _logger.LogInformation("客户端 {ConnectionId} 订阅了桥梁 {BridgeId}", Context.ConnectionId, bridgeId);
            await Clients.Caller.SendAsync("Subscribed", $"已订阅桥梁 {bridgeId} 的数据");
        }

        /// <summary>
        /// 取消订阅指定桥梁的传感器数据
        /// </summary>
        public async Task UnsubscribeBridge(int bridgeId)
        {
            var groupName = $"Bridge_{bridgeId}";
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);
            _logger.LogInformation("客户端 {ConnectionId} 取消订阅了桥梁 {BridgeId}", Context.ConnectionId, bridgeId);
            await Clients.Caller.SendAsync("Unsubscribed", $"已取消订阅桥梁 {bridgeId} 的数据");
        }

        /// <summary>
        /// 订阅所有传感器数据
        /// </summary>
        public async Task SubscribeAll()
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, "AllSensors");
            _logger.LogInformation("客户端 {ConnectionId} 订阅了所有传感器数据", Context.ConnectionId);
            await Clients.Caller.SendAsync("Subscribed", "已订阅所有传感器数据");
        }

        /// <summary>
        /// 取消订阅所有传感器数据
        /// </summary>
        public async Task UnsubscribeAll()
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, "AllSensors");
            _logger.LogInformation("客户端 {ConnectionId} 取消订阅了所有传感器数据", Context.ConnectionId);
            await Clients.Caller.SendAsync("Unsubscribed", "已取消订阅所有传感器数据");
        }

        /// <summary>
        /// 获取传感器列表
        /// </summary>
        public async Task GetSensors(int? bridgeId = null)
        {
            var sensors = await _sensorService.GetSensorTreeAsync(bridgeId);
            await Clients.Caller.SendAsync("SensorList", sensors);
        }

        /// <summary>
        /// 心跳检测
        /// </summary>
        public async Task Ping()
        {
            await Clients.Caller.SendAsync("Pong", DateTime.Now);
        }
    }
}
