﻿﻿﻿using BridgeVibrateDataSystem.Models.Simulation;
using BridgeVibrateDataSystem.Services;

namespace BridgeVibrateDataSystem.Text
{
    public  class WebsocketText
    {
        static async Task Main(string[] args)
        {
            // 创建桥梁参数（可以根据实际桥梁调整）
            var bridgeParams = new BridgeParameters
            {
                Length = 300,           // 300米跨度
                Width = 20,             // 20米宽
                NaturalFrequency = 1.8, // 1.8 Hz（大跨径桥梁）
                DampingRatio = 0.025,   // 2.5%阻尼
                RoughnessCoeff = 0.6    // 路面状况
            };

            var simulatores = new RealisticBridgeVibrationSimulator(bridgeParams);
            var simulator = new WebSocketMonitorService();

            Console.WriteLine("=== 真实场景桥梁振动监测系统 ===\n");
            Console.WriteLine("模拟特性:");
            Console.WriteLine("✓ 动态交通流（早晚高峰、车辆随机到达）");
            Console.WriteLine("✓ 环境变化（温度日变化、风速阵风、降雨）");
            Console.WriteLine("✓ 多车叠加效应（影响线、动力放大）");
            Console.WriteLine("✓ 传感器特性（漂移、噪声、量化误差）");
            Console.WriteLine("✓ 异常事件（超载、共振、损伤累积）");
            Console.WriteLine("✓ 多模态耦合振动");
            Console.WriteLine("✓ WebSocket实时传输");
            Console.WriteLine("\n开始监测...\n");

            // 连续监测
            int count = 0;
            while (count < 100)
            {
                var data = simulatores.GenerateRealtimeData();
                data.SensorStatus = data.SensorStatus + "==" + count;
                // 发送到WebSocket
                await simulator.SendDataToWebSocket(data);

                // 高亮显示异常状态
                if (data.SensorStatus != "NORMAL")
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($">>> {data}");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine(data);
                }

                Thread.Sleep(100); // 10Hz采样率
                count++;
            }

            // 模拟结构损伤场景
            Console.WriteLine("\n\n=== 模拟桥梁损伤场景 ===");
            simulatores.SetStructuralDamage(0.15); // 15%损伤

            for (int i = 0; i < 10; i++)
            {
                var data = simulatores.GenerateRealtimeData();

                await simulator.SendDataToWebSocket(data);

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(data);
                Console.ResetColor();
                Thread.Sleep(100);
            }

            Console.WriteLine("\n按任意键退出...");
            Console.ReadKey();
        }
    }
}
