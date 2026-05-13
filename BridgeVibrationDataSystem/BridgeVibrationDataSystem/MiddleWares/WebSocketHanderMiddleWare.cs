using Cms.WebApi.Models;
using Cms.WebApi.Models.VibrateData;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System;
using System.IO;
using System.Net.WebSockets;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace Cms.WebApi.MiddleWares
{
    public class WebSocketHanderMiddleWare
    {
        private readonly RequestDelegate next;
        public WebSocketHanderMiddleWare(RequestDelegate next)
        {
            this.next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            Console.WriteLine("执行了中间件");
            Console.WriteLine(context.Request.Path);
            if (context.Request.Path == "/ws")
            {
                // 判断请求是否是websocket
                if (context.WebSockets.IsWebSocketRequest)
                {
                    // 创建服务端的WebSocket对象与客户端进行通信。
                    var webSocket = await context.WebSockets.AcceptWebSocketAsync();
                    var guid = Guid.NewGuid().ToString();
                    Console.WriteLine($"创建websocket成功+{guid}");
                    WebsocketClient websocketClient = new WebsocketClient()
                    {
                        ClientId = guid,
                        WSocket = webSocket,
                    };
                    try
                    {
                        await HandleMessage(websocketClient);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.ToString());
                    }
                }
                else
                {

                    context.Response.StatusCode = 404;
                }
            }
            else
            {
                await next.Invoke(context);
            }
        }

        private async Task HandleMessage(WebsocketClient websocketClient)
        {
            var lastOutputTime = DateTime.Now;
            WebsocketClientCollection.Add(websocketClient);
            var fileName = "";
            WebSocketReceiveResult result = null;
            do
            {
                // 缓冲区，存储客户端发送过来的数据
                var buffer = new byte[1024 * 1024 * 6];
                // 通过ReceiveAsync接收客户端发送过来的数据，并且将其填充到buffer缓冲区中
                // 注意：ReceiveAsync方法是一个阻塞方法。
                result = await websocketClient.WSocket.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);
                // 获取实际数据内容，重新赋值给buffer
                buffer = buffer.Skip(0).Take(result.Count).ToArray();
                
                if (result.MessageType == WebSocketMessageType.Text && !result.CloseStatus.HasValue)
                {
                    // 文本数据
                    string str = System.Text.Encoding.UTF8.GetString(buffer);
                    var now = DateTime.Now;
                    if ((now - lastOutputTime).TotalSeconds >= 1) // 每秒最多输出一次
                    {
                        Console.WriteLine($"[{now:HH:mm:ss.fff}] 消息: {str}");
                        lastOutputTime = now;
                    }
                    //Console.WriteLine("接收的数据是："+str);
                    if (str.Contains("xxx$$,"))
                    {
                        fileName = str.Split(",")[1];
                    }
                    else
                    {
                        var Message = JsonConvert.DeserializeObject<VibrationData>(str);
                        // 只存储或处理特定消息
                        await ProcessMessageSelectively(str, Message.SensorStatus);
                        //var Message = JsonConvert.DeserializeObject<AccelerationSensorData>(str);
                        // Message.SensorId = websocketClient.ClientId;
                        //await MessageHandleRoute(Message,buffer);
                    }
                }

            } while (!result.CloseStatus.HasValue);

            WebsocketClientCollection.Remove(websocketClient);
            await websocketClient.WSocket.CloseAsync(result.CloseStatus.Value, result.CloseStatusDescription, CancellationToken.None);

        }
 

        private Task ProcessMessageSelectively(string message, string clientId)
        {
            // 调试时只关注特定类型的消息
            if (message.Contains("FAULT") || message.Contains("OVERLOAD_WARNING"))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"[!] 客户端 {clientId} 收到异常消息: {message}");
                Console.ResetColor();
            }
            else if (message.Contains("DAMAGE_DETECTED"))
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"[重要] 客户端 {clientId}: {message}");
                Console.ResetColor();
            }
            if (message.Contains("NORMAL"))
            {
                Console.WriteLine("传感器正常==============");
            }

            return Task.CompletedTask;
            // 其他消息可以忽略或简单计数
        }
        /// <summary>
        /// 处理传感器请求数据内容
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>     
        private async Task MessageHandleRoute(AccelerationSensorData message, Byte[] by)
        {
            var webSocket = WebsocketClientCollection.Get(message.SensorId!);
            switch (message.Action)
            {
                //传感器连接到服务端
                case "join":
                    /*var roomNum = message.Msg;
                    webSocket.RoomNo= roomNum;
                    var msg = $"欢迎{message.Nick}进入了{roomNum}";
                    var buffer = System.Text.Encoding.UTF8.GetBytes(msg);
                   await webSocket.WSocket!.SendAsync(new ArraySegment<byte>(buffer,0,buffer.Length),WebSocketMessageType.Text,true,CancellationToken.None);
                    */
                    break;
                //传感器发送数据到服务端所带请求头
                case "send_content":
                                     
                    var list = WebsocketClientCollection.GetClients(webSocket.ClientId);
                    list.ForEach(async client =>
                    {
                        var msg = $"{message.SensorName}:{message.FormattedTime}";//处理数据
                        var buffer = System.Text.Encoding.UTF8.GetBytes(msg);
                        
                        SaveFile(by);//保存传感器数据
                        
                        await client.WSocket.SendAsync(new ArraySegment<byte>(buffer, 0, buffer.Length), WebSocketMessageType.Text, true, CancellationToken.None);
                    });

                    break;
                //传感器与服务端断开连接
                case "leave":
                    var roomNumber = webSocket.RoomNo;
                    webSocket.RoomNo = "";
                    var leaveMsg = $"{message.SensorName}离开了房间{roomNumber}";
                    var leaveBuffer = System.Text.Encoding.UTF8.GetBytes(leaveMsg);
                    var listClients = WebsocketClientCollection.GetClients(roomNumber);
                    listClients.ForEach(async client =>
                    {
                        await client.WSocket.SendAsync(new ArraySegment<byte>(leaveBuffer, 0, leaveBuffer.Length), WebSocketMessageType.Text, true, CancellationToken.None);
                    });
                    break;
                default:
                    Console.WriteLine(message.ToString());
                    break;
            }
        }

        public async void SaveFile(byte[] data)
        {
            /* string fullPath = @"C:\Users\刘泉宏\Desktop\传感器数据.txt";

             // 添加时间戳
             string timestamp = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] ";
             byte[] timestampBytes = Encoding.UTF8.GetBytes(timestamp);

             using (FileStream fileStream = new FileStream(fullPath, FileMode.Append, FileAccess.Write, FileShare.Read))
             {
                 // 写入时间戳
                 await fileStream.WriteAsync(timestampBytes, 0, timestampBytes.Length);

                 // 写入数据
                 await fileStream.WriteAsync(data, 0, data.Length);

                 // 换行
                 byte[] newline = Encoding.UTF8.GetBytes(Environment.NewLine);
                 await fileStream.WriteAsync(newline, 0, newline.Length);
             }*/
            using (var memoryStream = new MemoryStream(data))
            {
                string fullPath = @"C:\Users\刘泉宏\Desktop\传感器数据.txt";

                // 将 FileMode.Create 改为 FileMode.Append
                using (FileStream fileStream = new FileStream(fullPath, FileMode.Append))
                {
                    await memoryStream.CopyToAsync(fileStream);
                }
            }
        }
    }
    class WebsocketClientCollection
    {
        public static List<WebsocketClient> websocketClients = new List<WebsocketClient>();

        public static void Add(WebsocketClient client)
        {
            websocketClients.Add(client);   
        }
        public static void Remove(WebsocketClient client)
        {
            websocketClients.Remove(client);
        }
        public static WebsocketClient Get(string guid)
        {
           return  websocketClients.Where(a => a.ClientId == guid).FirstOrDefault()!;
        }

        public static List<WebsocketClient> GetClients(string roomNum)
        {
          return   websocketClients.Where(a => a.ClientId == roomNum).ToList();
        }
    }
}
