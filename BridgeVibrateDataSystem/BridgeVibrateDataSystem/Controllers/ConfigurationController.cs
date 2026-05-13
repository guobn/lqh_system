using Microsoft.AspNetCore.Mvc;
using BridgeVibrateDataSystem.Services;
using BridgeVibrateDataSystem.Models.Sensor;

namespace BridgeVibrateDataSystem.Controllers
{
    /// <summary>
    /// 配置管理控制器
    /// 用于管理桥梁和传感器配置，与后端同步
    /// </summary>
    public class ConfigurationController : Controller
    {
        private readonly Services.ConfigurationManager _configManager;
        private readonly ISensorSimulator _sensorSimulator;
        private readonly ILogger<ConfigurationController> _logger;

        public ConfigurationController(
            Services.ConfigurationManager configManager,
            ISensorSimulator sensorSimulator,
            ILogger<ConfigurationController> logger)
        {
            _configManager = configManager;
            _sensorSimulator = sensorSimulator;
            _logger = logger;
        }

        /// <summary>
        /// 配置页面
        /// </summary>
        public async Task<IActionResult> Index()
        {
            // 加载桥梁列表
            var bridges = await _configManager.LoadBridgesAsync();
            ViewBag.Bridges = bridges;
            ViewBag.CurrentBridgeId = (_sensorSimulator as SensorSimulator)?.CurrentBridgeId ?? 0;
            ViewBag.Sensors = _configManager.Sensors;
            
            return View();
        }

        /// <summary>
        /// 加载桥梁配置
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> LoadBridge(int bridgeId)
        {
            try
            {
                var success = await _configManager.LoadBridgeDetailsAsync(bridgeId);
                if (success)
                {
                    // 同时加载传感器
                    await _configManager.LoadSensorsAsync(bridgeId);
                    
                    // 重新初始化模拟器
                    if (_sensorSimulator is SensorSimulator simulator)
                    {
                        await simulator.LoadConfigurationFromBackendAsync(bridgeId);
                    }
                    
                    _logger.LogInformation($"成功加载桥梁 {bridgeId} 的配置");
                    return Json(new { success = true, message = "桥梁配置加载成功" });
                }
                
                return Json(new { success = false, message = "无法加载桥梁配置" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"加载桥梁 {bridgeId} 配置失败");
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// 获取当前传感器列表
        /// </summary>
        [HttpGet]
        public IActionResult GetSensors()
        {
            var sensors = _configManager.Sensors.Select(s => new
            {
                s.SensorId,
                s.SensorType,
                s.Location,
                s.Status,
                s.MinRange,
                s.MaxRange,
                s.SampleRate
            });
            
            return Json(new { success = true, data = sensors });
        }

        /// <summary>
        /// 添加传感器
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> AddSensor([FromBody] AddSensorViewModel model)
        {
            try
            {
                if (_sensorSimulator is not SensorSimulator simulator)
                {
                    return Json(new { success = false, message = "模拟器未正确初始化" });
                }

                var sensor = new SensorConfiguration
                {
                    SensorId = model.SensorId,
                    SensorType = model.SensorType,
                    Location = model.Location,
                    MinRange = model.MinRange,
                    MaxRange = model.MaxRange,
                    SampleRate = model.SampleRate,
                    Status = SensorState.Online
                };

                var success = await simulator.AddSensorAsync(sensor);
                
                if (success)
                {
                    return Json(new { success = true, message = $"传感器 {model.SensorId} 添加成功" });
                }
                
                return Json(new { success = false, message = "添加传感器失败" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "添加传感器失败");
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// 删除传感器
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> RemoveSensor(string sensorId)
        {
            try
            {
                if (_sensorSimulator is not SensorSimulator simulator)
                {
                    return Json(new { success = false, message = "模拟器未正确初始化" });
                }

                var success = await simulator.RemoveSensorAsync(sensorId);
                
                if (success)
                {
                    return Json(new { success = true, message = $"传感器 {sensorId} 删除成功" });
                }
                
                return Json(new { success = false, message = "删除传感器失败" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"删除传感器 {sensorId} 失败");
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// 更新传感器状态
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> UpdateSensorStatus(string sensorId, string status)
        {
            try
            {
                var success = await _configManager.UpdateSensorStatusAsync(sensorId, status);
                
                if (success)
                {
                    return Json(new { success = true, message = $"传感器 {sensorId} 状态更新为 {status}" });
                }
                
                return Json(new { success = false, message = "更新传感器状态失败" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"更新传感器 {sensorId} 状态失败");
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// 获取传感器类型列表
        /// </summary>
        [HttpGet]
        public IActionResult GetSensorTypes()
        {
            var types = _configManager.SensorTypes.Select(t => new
            {
                TypeId = t.Value.TypeId,
                TypeName = t.Value.TypeName,
                TypeCode = t.Key,
                Unit = t.Value.Unit
            });
            
            return Json(new { success = true, data = types });
        }

        /// <summary>
        /// 设置后端API地址
        /// </summary>
        [HttpPost]
        public IActionResult SetBackendUrl([FromBody] SetBackendUrlViewModel model)
        {
            try
            {
                _configManager.SetBackendUrl(model.Url);
                return Json(new { success = true, message = "后端地址设置成功" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "设置后端地址失败");
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// 获取当前配置状态
        /// </summary>
        [HttpGet]
        public IActionResult GetStatus()
        {
            var simulator = _sensorSimulator as SensorSimulator;
            
            return Json(new
            {
                success = true,
                data = new
                {
                    CurrentBridgeId = simulator?.CurrentBridgeId ?? 0,
                    BridgeParameters = _configManager.CurrentBridge,
                    SensorCount = _configManager.Sensors.Count,
                    Sensors = _configManager.Sensors.Select(s => new
                    {
                        s.SensorId,
                        s.SensorType,
                        s.Location,
                        s.Status
                    })
                }
            });
        }
    }

    /// <summary>
    /// 添加传感器视图模型
    /// </summary>
    public class AddSensorViewModel
    {
        public string SensorId { get; set; } = string.Empty;
        public string SensorType { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public decimal? MinRange { get; set; }
        public decimal? MaxRange { get; set; }
        public int? SampleRate { get; set; }
    }

    /// <summary>
    /// 设置后端地址视图模型
    /// </summary>
    public class SetBackendUrlViewModel
    {
        public string Url { get; set; } = string.Empty;
    }
}
