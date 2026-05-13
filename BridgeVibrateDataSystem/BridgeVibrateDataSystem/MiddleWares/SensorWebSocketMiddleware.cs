using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using MQTTnet;
using BridgeVibrateDataSystem.Models.Sensor;

namespace BridgeVibrateDataSystem.MiddleWares
{
    public class SensorWebSocketMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly JsonSerializerOptions _jsonOptions;
        private readonly BridgeVibrateDataSystem.Services.ISensorSimulator _sensorSimulator;
        
        // 存储所有连接的WebSocket客户端
        private static readonly ConcurrentDictionary<string, WebSocket> _clients = new();

        public SensorWebSocketMiddleware(RequestDelegate next, BridgeVibrateDataSystem.Services.ISensorSimulator sensorSimulator)
        {
            _next = next;
            _sensorSimulator = sensorSimulator;
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = false
            };
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (context.Request.Path == "/ws")
            {
                if (context.WebSockets.IsWebSocketRequest)
                {
                    var webSocket = await context.WebSockets.AcceptWebSocketAsync();
                    var clientId = Guid.NewGuid().ToString();
                    
                    _clients.TryAdd(clientId, webSocket);
                    Console.WriteLine($"传感器WebSocket客户端连接: {clientId}");
                    
                    try
                    {
                        await HandleWebSocketConnection(clientId, webSocket);
                    }
                    finally
                    {
                        _clients.TryRemove(clientId, out _);
                        Console.WriteLine($"传感器WebSocket客户端断开: {clientId}");
                    }
                }
                else
                {
                    context.Response.StatusCode = 400;
                }
            }
            else
            {
                await _next(context);
            }
        }

        private async Task HandleWebSocketConnection(string clientId, WebSocket webSocket)
        {
            var buffer = new byte[1024 * 4];
            
            try
            {
                while (webSocket.State == WebSocketState.Open)
                {
                    var result = await webSocket.ReceiveAsync(
                        new ArraySegment<byte>(buffer), CancellationToken.None);

                    if (result.MessageType == WebSocketMessageType.Text)
                    {
                        var message = Encoding.UTF8.GetString(buffer, 0, result.Count);
                        Console.WriteLine($"收到来自 {clientId} 的消息: {message}");
                        
                        // 可以处理客户端发送的命令
                        await HandleClientMessage(clientId, message);
                    }
                    else if (result.MessageType == WebSocketMessageType.Close)
                    {
                        await webSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, 
                            "客户端主动关闭", CancellationToken.None);
                        break;
                    }
                }
            }
            catch (WebSocketException ex)
            {
                Console.WriteLine($"WebSocket异常: {ex.Message}");
            }
        }

        private async Task HandleClientMessage(string clientId, string message)
        {
            try
            {
                var command = JsonSerializer.Deserialize<dynamic>(message, _jsonOptions);
                
                // 处理外部系统发送的传感器命令
                if (command?.type?.ToString()?.ToLower() == "sensor_command" || 
                    (command?.SensorId != null && command?.Command != null))
                {
                    // 处理传感器命令
                    var sensorCommand = new BridgeVibrateDataSystem.Models.Sensor.SensorCommand
                    {
                        SensorId = command.sensorId?.ToString() ?? command.SensorId?.ToString(),
                        Command = command.command?.ToString() ?? command.Command?.ToString(),
                        Parameters = command.parameters ?? command.Parameters
                    };
                    
                    // 获取ISensorSimulator实例
                    var simulator = GetSensorSimulator();
                    if (simulator != null)
                    {
                        var result = simulator.ProcessSensorCommand(sensorCommand);
                        await SendMessageAsync(clientId, new { type = "sensor_command_response", success = true, message = result });
                        
                        // 广播传感器状态更新
                        var statuses = simulator.GetAllSensorStatuses();
                        await BroadcastSensorStatusesAsync(statuses);
                    }
                    else
                    {
                        await SendMessageAsync(clientId, new { type = "error", message = "传感器模拟器未初始化" });
                    }
                }
                else if (command?.type?.ToString()?.ToLower() == "ping")
                {
                    await SendMessageAsync(clientId, new { type = "pong", timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() });
                }
                else if (command?.type?.ToString()?.ToLower() == "subscribe")
                {
                    await SendMessageAsync(clientId, new { type = "subscribed", message = "已订阅传感器数据" });
                    
                    // 发送当前所有传感器状态
                    var simulator = GetSensorSimulator();
                    if (simulator != null)
                    {
                        var statuses = simulator.GetAllSensorStatuses();
                        await SendMessageAsync(clientId, new { type = "sensor_statuses", data = statuses });
                    }
                }
                else
                {
                    await SendMessageAsync(clientId, new { type = "error", message = "未知命令" });
                }
            }
            catch (Exception ex)
            {
                await SendMessageAsync(clientId, new { type = "error", message = $"命令处理失败: {ex.Message}" });
            }
        }
        
        /// <summary>
        /// 获取传感器模拟器实例
        /// </summary>
        private BridgeVibrateDataSystem.Services.ISensorSimulator GetSensorSimulator()
        {
            return _sensorSimulator;
        }

        /// <summary>
        /// 向指定客户端发送消息
        /// </summary>
        public static async Task SendMessageAsync(string clientId, object message)
        {
            if (_clients.TryGetValue(clientId, out var webSocket) && 
                webSocket.State == WebSocketState.Open)
            {
                var json = JsonSerializer.Serialize(message, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    WriteIndented = false
                });
                
                var buffer = Encoding.UTF8.GetBytes(json);
                await webSocket.SendAsync(new ArraySegment<byte>(buffer), 
                    WebSocketMessageType.Text, true, CancellationToken.None);
            }
        }

        /// <summary>
        /// 向所有客户端广播传感器数据
        /// </summary>
        public static async Task BroadcastSensorDataAsync(dynamic data)
        {
            // 直接序列化数据为JSON数组格式
            var json = JsonSerializer.Serialize(data, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = false
            });

            Console.WriteLine($"[WebSocket广播] 发送数据: {json}");

            var buffer = Encoding.UTF8.GetBytes(json);
            var tasks = new List<Task>();

            foreach (var (clientId, webSocket) in _clients)
            {
                if (webSocket.State == WebSocketState.Open)
                {
                    tasks.Add(webSocket.SendAsync(new ArraySegment<byte>(buffer), 
                        WebSocketMessageType.Text, true, CancellationToken.None));
                }
            }

            await Task.WhenAll(tasks);
        }

        /// <summary>
        /// 向所有客户端广播传感器状态
        /// </summary>
        public static async Task BroadcastSensorStatusesAsync(dynamic statuses)
        {
            var message = new
            {
                type = "sensor_statuses",
                timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
                data = statuses
            };

            var json = JsonSerializer.Serialize(message, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = false
            });

            var buffer = Encoding.UTF8.GetBytes(json);
            var tasks = new List<Task>();

            foreach (var (clientId, webSocket) in _clients)
            {
                if (webSocket.State == WebSocketState.Open)
                {
                    tasks.Add(webSocket.SendAsync(new ArraySegment<byte>(buffer), 
                        WebSocketMessageType.Text, true, CancellationToken.None));
                }
            }

            await Task.WhenAll(tasks);
        }

        /// <summary>
        /// 获取当前连接数
        /// </summary>
        public static int GetConnectionCount()
        {
            return _clients.Count;
        }

        /// <summary>
        /// 获取所有客户端ID
        /// </summary>
        public static IEnumerable<string> GetClientIds()
        {
            return _clients.Keys;
        }
    }

    /// <summary>
    /// WebSocket命令模型
    /// </summary>
    public class WebSocketCommand
    {
        public string? Type { get; set; }
        public object? Data { get; set; }
    }
}