using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using BridgeVibrationDataSystem.Models.BridgeHealth;
using BridgeVibrationDataSystem.Models.SensorData;
using BridgeVibrationDataSystem.Services;
using BridgeVibrationDataSystem.Utils;
using System.IService;

namespace BridgeVibrationDataSystem.MiddleWares
{
    public class SimulatorWebSocketMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<SimulatorWebSocketMiddleware> _logger;
        private readonly IServiceProvider _serviceProvider;

        public SimulatorWebSocketMiddleware(
            RequestDelegate next,
            ILogger<SimulatorWebSocketMiddleware> logger,
            IServiceProvider serviceProvider)
        {
            _next = next;
            _logger = logger;
            _serviceProvider = serviceProvider;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            _logger.LogInformation("收到请求路径: {Path}", context.Request.Path);

            if (context.Request.Path == "/ws")
            {
                if (!context.WebSockets.IsWebSocketRequest)
                {
                    context.Response.StatusCode = StatusCodes.Status400BadRequest;
                    return;
                }

                var webSocket = await context.WebSockets.AcceptWebSocketAsync();
                var clientId = Guid.NewGuid().ToString();
                _logger.LogInformation("模拟器 WebSocket 连接成功, ClientId: {ClientId}", clientId);
                Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] 模拟器已连接, ClientId: {clientId}");

                try
                {
                    await HandleSimulatorConnection(webSocket, clientId);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "处理模拟器 WebSocket 连接时发生异常");
                    Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] 连接异常: {ex.Message}");
                }

                return;
            }

            await _next(context);
        }

        private async Task HandleSimulatorConnection(WebSocket webSocket, string clientId)
        {
            var buffer = new byte[1024 * 1024 * 10];
            WebSocketReceiveResult? result = null;

            do
            {
                try
                {
                    result = await webSocket.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);

                    if (result.MessageType == WebSocketMessageType.Text && !result.CloseStatus.HasValue)
                    {
                        var message = Encoding.UTF8.GetString(buffer, 0, result.Count);
                        await ProcessSensorData(message, clientId);
                    }
                    else if (result.MessageType == WebSocketMessageType.Close)
                    {
                        Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] 模拟器断开连接, ClientId: {clientId}");
                        break;
                    }
                }
                catch (WebSocketException wsEx)
                {
                    _logger.LogError(wsEx, "WebSocket 通讯异常");
                    Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] WebSocket 异常: {wsEx.Message}");
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "处理模拟器数据时发生异常");
                    Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] 处理异常: {ex.Message}");
                }
            } while (result == null || !result.CloseStatus.HasValue);

            if (result?.CloseStatus.HasValue == true)
            {
                await webSocket.CloseAsync(result.CloseStatus.Value, result.CloseStatusDescription, CancellationToken.None);
            }
        }

        private async Task ProcessSensorData(string jsonData, string clientId)
        {
            try
            {
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    Converters = { new SensorDataConverter() }
                };

                var (sensorDataList, sourceClientId, sourceInstanceName) = DeserializePayload(jsonData, clientId, options);
                if (sensorDataList == null || sensorDataList.Count == 0)
                {
                    Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] 未能解析传感器数据消息");
                    return;
                }

                Console.WriteLine($"\n========== [{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] 收到 {sensorDataList.Count} 条传感器数据 ==========");
                Console.WriteLine($"来源 ClientId: {sourceClientId}, InstanceName: {sourceInstanceName ?? "(unknown)"}");

                foreach (var sensorData in sensorDataList)
                {
                    PrintSensorData(sensorData);
                }

                Console.WriteLine("========== 数据接收结束 ==========");

                using (var scope = _serviceProvider.CreateScope())
                {
                    var sensorMonitoringService = scope.ServiceProvider.GetRequiredService<ISensorMonitoringService>();
                    var batchResult = await sensorMonitoringService.ProcessBatchAsync(
                        sensorDataList,
                        DateTime.Now,
                        sourceClientId,
                        sourceInstanceName);

                    Console.WriteLine(
                        $"  处理完成: 实时 {batchResult.RealtimeData.Count} 条, 入库 {batchResult.PersistedSensorDataCount} 条, 报警 {batchResult.GeneratedAlarmCount} 条");

                    foreach (var warning in batchResult.Warnings)
                    {
                        Console.WriteLine($"  警告: {warning}");
                    }
                }

                var assessment = BridgeHealthEvaluator.AssessBridgeHealth(sensorDataList);
                BridgeHealthConsolePrinter.PrintHealthAssessment(assessment);

                if (assessment.OverallStatus >= BridgeHealthStatus.LightDamage)
                {
                    Console.WriteLine();
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("!!! 桥梁健康评估提示结构可能存在轻微损伤，请关注相关传感器数据变化 !!!");
                    Console.ResetColor();
                    Console.WriteLine();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "解析传感器数据消息失败");
                Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] 解析失败: {ex.Message}");
                Console.WriteLine($"消息片段: {jsonData.Substring(0, Math.Min(200, jsonData.Length))}...");
            }
        }

        private static (List<SensorDataBase>? Data, string SourceClientId, string? SourceInstanceName) DeserializePayload(
            string jsonData,
            string defaultClientId,
            JsonSerializerOptions options)
        {
            using var document = JsonDocument.Parse(jsonData);
            var root = document.RootElement;

            if (root.ValueKind == JsonValueKind.Array)
            {
                var list = JsonSerializer.Deserialize<List<SensorDataBase>>(root.GetRawText(), options);
                if (list != null && list.Count > 0)
                {
                    return (list, defaultClientId, null);
                }

                return (null, defaultClientId, null);
            }

            if (root.ValueKind != JsonValueKind.Object)
            {
                return (null, defaultClientId, null);
            }

            if (root.TryGetProperty("data", out var dataElement) && dataElement.ValueKind == JsonValueKind.Array)
            {
                var list = JsonSerializer.Deserialize<List<SensorDataBase>>(dataElement.GetRawText(), options);
                if (list != null && list.Count > 0)
                {
                    var sourceClientId = root.TryGetProperty("sourceClientId", out var sourceClientIdElement)
                        ? sourceClientIdElement.GetString()
                        : null;
                    var sourceInstanceName = root.TryGetProperty("instanceName", out var instanceNameElement)
                        ? instanceNameElement.GetString()
                        : null;

                    return (
                        list,
                        string.IsNullOrWhiteSpace(sourceClientId) ? defaultClientId : sourceClientId!,
                        sourceInstanceName);
                }

                return (null, defaultClientId, null);
            }

            var singleData = JsonSerializer.Deserialize<SensorDataBase>(root.GetRawText(), options);
            if (singleData != null)
            {
                return (new List<SensorDataBase> { singleData }, defaultClientId, null);
            }

            return (null, defaultClientId, null);
        }

        private void PrintSensorData(SensorDataBase sensorData)
        {
            var originalColor = Console.ForegroundColor;

            switch (sensorData.SensorStatus?.ToUpperInvariant())
            {
                case "NORMAL":
                    Console.ForegroundColor = ConsoleColor.Green;
                    break;
                case "WARNING":
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    break;
                case "ERROR":
                case "CRITICAL":
                case "ALARM":
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.White;
                    break;
            }

            Console.WriteLine($"  {sensorData}");
            Console.ForegroundColor = originalColor;
        }
    }
}
