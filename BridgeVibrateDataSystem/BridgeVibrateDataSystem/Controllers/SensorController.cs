﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿using BridgeVibrateDataSystem.Models.Sensor;
using BridgeVibrateDataSystem.Models.Simulation;
using BridgeVibrateDataSystem.Services;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace BridgeVibrateDataSystem.Controllers
{
    public class SensorController : Controller
    {
        private readonly ISensorSimulator _simulator;
        private readonly WebSocketMonitorService _monitorService;

        public SensorController(ISensorSimulator simulator, WebSocketMonitorService monitorService)
        {
            _simulator = simulator;
            _monitorService = monitorService;
        }

        public IActionResult ControlPanel()
        {
            var parameters = _simulator.GetParameters();
            var status = _simulator.GetStatus();

            ViewBag.Parameters = parameters;
            ViewBag.Status = status;
            
            // 获取当前桥梁信息
            if (_simulator is SensorSimulator simulator)
            {
                ViewBag.CurrentBridgeId = simulator.CurrentBridgeId;
                ViewBag.BridgeParameters = simulator.ConfigManager.CurrentBridge;
                ViewBag.Sensors = simulator.CurrentSensors;
            }
            else
            {
                ViewBag.CurrentBridgeId = 0;
                ViewBag.BridgeParameters = null;
                ViewBag.Sensors = new List<SensorConfiguration>();
            }

            return View();
        }

        [HttpPost]
        public IActionResult StartSimulation()
        {
            try
            {
                _simulator.Start();
                return Json(new { success = true, message = "模拟器已启动" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"启动失败: {ex.Message}" });
            }
        }

        [HttpPost]
        public IActionResult StopSimulation()
        {
            try
            {
                _simulator.Stop();
                return Json(new { success = true, message = "模拟器已停止" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"停止失败: {ex.Message}" });
            }
        }

        [HttpGet]
        public IActionResult GetSensorData()
        {
            var data = _simulator.GenerateData();
            
            return Json(data);
            //return Json(data);
        }

        [HttpGet]
        public IActionResult GetStatus()
        {
            var status = _simulator.GetStatus();
            return Json(status);
        }

        [HttpPost]
        public IActionResult UpdateBridgeParameters([FromBody] BridgeParameters parameters)
        {
            try
            {
                _simulator.UpdateBridgeParameters(parameters);
                return Json(new { success = true, message = "桥梁参数已更新" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"更新失败: {ex.Message}" });
            }
        }

        [HttpPost]
        public IActionResult UpdateSceneMode([FromBody] SceneMode mode)
        {
            try
            {
                _simulator.UpdateSceneMode(mode);
                return Json(new { success = true, message = $"场景模式已切换为: {mode}" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"切换失败: {ex.Message}" });
            }
        }

        [HttpPost]
        public IActionResult UpdateEnvironmentParameters([FromBody] EnvironmentParameters parameters)
        {
            try
            {
                _simulator.UpdateEnvironmentParameters(parameters);
                return Json(new { success = true, message = "环境参数已更新" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"更新失败: {ex.Message}" });
            }
        }

        [HttpPost]
        public IActionResult UpdateVehicleParameters([FromBody] VehicleParameters parameters)
        {
            try
            {
                _simulator.UpdateVehicleParameters(parameters);
                return Json(new { success = true, message = "车辆参数已更新" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"更新失败: {ex.Message}" });
            }
        }

        [HttpPost]
        public IActionResult SetStructuralDamage([FromBody] double damage)
        {
            try
            {
                _simulator.SetStructuralDamage(damage);
                return Json(new { success = true, message = $"结构损伤程度已设置为: {damage:P0}" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"设置失败: {ex.Message}" });
            }
        }

        [HttpPost]
        public IActionResult TriggerAnomaly([FromBody] AnomalyType anomaly)
        {
            try
            {
                _simulator.TriggerAnomaly(anomaly);
                return Json(new { success = true, message = $"异常事件已触发: {anomaly}" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"触发失败: {ex.Message}" });
            }
        }

        [HttpGet]
        public IActionResult GetParameters()
        {
            var parameters = _simulator.GetParameters();
            return Json(parameters);
        }

        [HttpGet]
        public IActionResult GetAllSensorStatuses()
        {
            var statuses = _simulator.GetAllSensorStatuses();
            return Json(statuses);
        }

        [HttpPost]
        public IActionResult SetWebSocketServer([FromBody] string serverUrl)
        {
            try
            {
                _monitorService.SetServerUrl(serverUrl);
                return Json(new { success = true, message = $"WebSocket服务器地址已设置为: {serverUrl}" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"设置失败: {ex.Message}" });
            }
        }

        [HttpGet]
        public IActionResult GetWebSocketServer()
        {
            return Json(new { serverUrl = _monitorService.ServerUrl });
        }

        [HttpPost]
        public async Task<IActionResult> ConnectWebSocket()
        {
            try
            {
                bool connected = await _monitorService.ConnectAsync();
                if (connected)
                {
                    return Json(new { success = true, message = "WebSocket连接成功" });
                }
                else
                {
                    return Json(new { success = false, message = "WebSocket连接失败" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"连接失败: {ex.Message}" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> DisconnectWebSocket()
        {
            try
            {
                await _monitorService.DisconnectAsync();
                return Json(new { success = true, message = "WebSocket已断开" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"断开失败: {ex.Message}" });
            }
        }

        [HttpGet]
        public IActionResult GetWebSocketStatus()
        {
            return Json(new { isConnected = _monitorService.IsConnected });
        }
    }
}
