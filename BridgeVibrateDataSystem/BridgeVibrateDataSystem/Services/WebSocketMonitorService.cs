using System;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace BridgeVibrateDataSystem.Services
{
    public class WebSocketMonitorService
    {
        private ClientWebSocket _webSocket;
        private string _serverUrl = "ws://localhost:5103/ws";
        private bool _isConnected = false;
        private readonly object _lockObject = new object();

        public WebSocketMonitorService()
        {
        }

        /// <summary>
        /// 设置WebSocket服务器地址
        /// </summary>
        public void SetServerUrl(string url)
        {
            _serverUrl = url;
        }

        /// <summary>
        /// 连接到WebSocket服务器
        /// </summary>
        public async Task<bool> ConnectAsync()
        {
            lock (_lockObject)
            {
                if (_isConnected && _webSocket?.State == WebSocketState.Open)
                {
                    return true;
                }
            }

            try
            {
                _webSocket = new ClientWebSocket();
                await _webSocket.ConnectAsync(new Uri(_serverUrl), CancellationToken.None);
                
                lock (_lockObject)
                {
                    _isConnected = true;
                }
                
                Console.WriteLine($"已连接到WebSocket服务器: {_serverUrl}");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"连接WebSocket服务器失败: {ex.Message}");
                lock (_lockObject)
                {
                    _isConnected = false;
                }
                return false;
            }
        }

        /// <summary>
        /// 断开WebSocket连接
        /// </summary>
        public async Task DisconnectAsync()
        {
            lock (_lockObject)
            {
                if (!_isConnected || _webSocket == null)
                {
                    return;
                }
            }

            try
            {
                if (_webSocket.State == WebSocketState.Open)
                {
                    await _webSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "正常关闭", CancellationToken.None);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"断开WebSocket连接失败: {ex.Message}");
            }
            finally
            {
                _webSocket?.Dispose();
                _webSocket = null;
                lock (_lockObject)
                {
                    _isConnected = false;
                }
                Console.WriteLine("WebSocket连接已断开");
            }
        }

        /// <summary>
        /// 发送数据到WebSocket服务器
        /// </summary>
        public async Task SendDataToWebSocket(dynamic data)
        {
            // 如果未连接，尝试连接
            if (!_isConnected || _webSocket?.State != WebSocketState.Open)
            {
                bool connected = await ConnectAsync();
                if (!connected)
                {
                    Console.WriteLine("无法连接到WebSocket服务器，数据发送失败");
                    return;
                }
            }

            try
            {
                // 将数据序列化为JSON
                var json = JsonSerializer.Serialize(data, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    WriteIndented = false
                });

                var buffer = Encoding.UTF8.GetBytes(json);

                await _webSocket.SendAsync(
                    new ArraySegment<byte>(buffer),
                    WebSocketMessageType.Text,
                    true,
                    CancellationToken.None);

                Console.WriteLine($"数据已发送到WebSocket服务器: {json.Substring(0, Math.Min(100, json.Length))}...");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"发送数据失败: {ex.Message}");
                lock (_lockObject)
                {
                    _isConnected = false;
                }
            }
        }

        /// <summary>
        /// 检查连接状态
        /// </summary>
        public bool IsConnected
        {
            get
            {
                lock (_lockObject)
                {
                    return _isConnected && _webSocket?.State == WebSocketState.Open;
                }
            }
        }

        /// <summary>
        /// 获取当前服务器地址
        /// </summary>
        public string ServerUrl => _serverUrl;
    }
}
