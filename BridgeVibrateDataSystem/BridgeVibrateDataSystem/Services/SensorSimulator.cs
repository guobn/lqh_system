using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using BridgeVibrateDataSystem.MiddleWares;
using BridgeVibrateDataSystem.Models.Enum;
using BridgeVibrateDataSystem.Models.Simulation;
using BridgeVibrateDataSystem.Models.Sensor;

namespace BridgeVibrateDataSystem.Services
{
    /// <summary>
    /// 完整的传感器模拟器服务
    /// </summary>
    public class SensorSimulator : ISensorSimulator
    {
        private RealisticBridgeVibrationSimulator _simulator;
        private Timer? _generationTimer;
        private bool _isRunning;
        private SceneMode _currentMode;
        private readonly object _lockObject = new object();

        // 缓存最新数据
        private VibrationData? _latestData;
        private readonly List<VibrationData> _dataHistory;
        private const int MaxHistorySize = 100;

        // 参数
        private BridgeParameters _bridgeParameters;
        private EnvironmentParameters _environmentParameters;
        private VehicleParameters _vehicleParameters;

        // 状态
        private long _dataGeneratedCount;
        private DateTime _startTime;
        private string? _lastAnomaly;

        // WebSocket服务
        private readonly WebSocketMonitorService _webSocketService;
        
        // 配置管理器
        private readonly ConfigurationManager _configManager;
        
        // 传感器数据生成器 - 必须初始化为空列表而非null
        private List<ISensorDataGenerator> _sensorGenerators = new List<ISensorDataGenerator>();
        
        // 传感器状态管理
        private Dictionary<string, SensorStatusInfo> _sensorStatuses = new Dictionary<string, SensorStatusInfo>();
        
        // 当前桥梁ID
        private int _currentBridgeId;
        
        // 定期刷新传感器列表的定时器
        private Timer? _refreshTimer;
        private readonly TimeSpan _refreshInterval = TimeSpan.FromMinutes(5); // 5分钟刷新一次

        public SensorSimulator(WebSocketMonitorService webSocketService, ConfigurationManager configManager)
        {
            _webSocketService = webSocketService;
            _configManager = configManager;
            _dataHistory = new List<VibrationData>();
            _currentMode = SceneMode.NormalTraffic;

            // 初始化默认参数
            InitializeDefaultParameters();
            
            // 初始化默认传感器生成器（在没有选择桥梁时使用）
            InitializeDefaultSensorGenerators();
        }
        
        /// <summary>
        /// 从后端加载配置
        /// </summary>
        public async Task<bool> LoadConfigurationFromBackendAsync(int bridgeId)
        {
            if (bridgeId <= 0)
            {
                Console.WriteLine("错误: 桥梁ID无效");
                return false;
            }
            
            _currentBridgeId = bridgeId;
            
            Console.WriteLine($"正在从后端加载桥梁 {bridgeId} 的配置...");
            
            // 先停止模拟器（如果正在运行）
            bool wasRunning = _isRunning;
            if (wasRunning)
            {
                Stop();
            }
            
            try
            {
                // 加载桥梁详情
                var bridgeLoaded = await _configManager.LoadBridgeDetailsAsync(bridgeId);
                if (bridgeLoaded)
                {
                    // 更新桥梁参数
                    _bridgeParameters = _configManager.CurrentBridge;
                    _simulator = new RealisticBridgeVibrationSimulator(_bridgeParameters);
                    Console.WriteLine($"已加载桥梁配置: 长度={_bridgeParameters.Length}m, 宽度={_bridgeParameters.Width}m");
                }
                else
                {
                    Console.WriteLine("警告: 无法从后端加载桥梁配置，使用默认配置");
                }
                
                // 加载传感器列表
                var sensorsLoaded = await _configManager.LoadSensorsAsync(bridgeId);
                if (sensorsLoaded)
                {
                    Console.WriteLine($"从后端加载了 {_configManager.Sensors.Count} 个传感器");
                }
                else
                {
                    Console.WriteLine("警告: 无法从后端加载传感器配置");
                }
                
                // 初始化传感器生成器（根据加载的配置）
                InitializeSensorGenerators();
                
                // 如果之前在运行，重新启动
                if (wasRunning)
                {
                    Start();
                }
                
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"加载配置时发生错误: {ex.Message}");
                return false;
            }
        }
        
        /// <summary>
        /// 获取配置管理器
        /// </summary>
        public ConfigurationManager ConfigManager => _configManager;
        
        /// <summary>
        /// 获取当前桥梁ID
        /// </summary>
        public int CurrentBridgeId => _currentBridgeId;
        
        /// <summary>
        /// 获取当前传感器列表
        /// </summary>
        public IReadOnlyList<SensorConfiguration> CurrentSensors => _configManager.Sensors.AsReadOnly();
        
        /// <summary>
        /// 初始化传感器数据生成器（从配置管理器加载的传感器配置）
        /// </summary>
        private void InitializeSensorGenerators()
        {
            lock (_lockObject)
            {
                // 清空现有生成器
                _sensorGenerators.Clear();
                _sensorStatuses.Clear();
                
                // 如果配置管理器中有传感器配置，使用它们
                if (_configManager.Sensors.Count > 0)
                {
                    int onlineCount = 0;
                    int offlineCount = 0;
                    int unsupportedCount = 0;
                    
                    foreach (var sensorConfig in _configManager.Sensors)
                    {
                        Console.WriteLine($"  检查传感器: {sensorConfig.SensorId}, 类型: {sensorConfig.SensorType}, 状态: {sensorConfig.Status}");
                        
                        // 只创建在线状态的传感器生成器
                        if (sensorConfig.Status == SensorState.Online)
                        {
                            onlineCount++;
                            var generator = CreateSensorGenerator(sensorConfig);
                            if (generator != null)
                            {
                                _sensorGenerators.Add(generator);
                                _sensorStatuses[sensorConfig.SensorId] = new SensorStatusInfo
                                {
                                    SensorId = sensorConfig.SensorId,
                                    SensorType = sensorConfig.SensorType,
                                    State = SensorState.Online,
                                    LastUpdated = DateTime.Now
                                };
                                Console.WriteLine($"    -> 已创建生成器");
                            }
                            else
                            {
                                unsupportedCount++;
                                Console.WriteLine($"    -> 不支持的传感器类型，跳过");
                            }
                        }
                        else
                        {
                            offlineCount++;
                            Console.WriteLine($"    -> 状态为 {sensorConfig.Status}，跳过");
                        }
                    }
                    
                    Console.WriteLine($"传感器统计: 在线={onlineCount}, 离线={offlineCount}, 不支持={unsupportedCount}");
                    Console.WriteLine($"已初始化 {_sensorGenerators.Count} 个传感器生成器（来自后端配置）");
                }
                else
                {
                    // 如果没有从后端加载到传感器，使用默认配置
                    InitializeDefaultSensorGenerators();
                }
            }
        }
        
        /// <summary>
        /// 创建单个传感器生成器
        /// </summary>
        private ISensorDataGenerator? CreateSensorGenerator(SensorConfiguration config)
        {
            return config.SensorType switch
            {
                "Temperature" => new TemperatureSensorGenerator(config.SensorId, _environmentParameters),
                "Humidity" => new HumiditySensorGenerator(config.SensorId, _environmentParameters),
                "WindSpeed" => new WindSpeedSensorGenerator(config.SensorId, _environmentParameters),
                "Pressure" => new PressureSensorGenerator(config.SensorId, _environmentParameters),
                "Vibration" => new VibrationSensorGenerator(config.SensorId, _simulator),
                "Displacement" => new DisplacementSensorGenerator(config.SensorId, _simulator),
                "Strain" => new StrainSensorGenerator(config.SensorId, _simulator),
                "Rainfall" => new RainfallSensorGenerator(config.SensorId, _environmentParameters),
                "Traffic" => new TrafficSensorGenerator(config.SensorId, _vehicleParameters, _simulator),
                _ => null
            };
        }

        /// <summary>
        /// 初始化默认传感器生成器（当没有后端配置时使用）
        /// </summary>
        private void InitializeDefaultSensorGenerators()
        {
            _sensorGenerators.Clear();
            _sensorStatuses.Clear();
            
            var defaultSensors = new List<(string id, string type)>
            {
                ("TEMP-001", "Temperature"),
                ("TEMP-002", "Temperature"),
                ("HUM-001", "Humidity"),
                ("WIND-001", "WindSpeed"),
                ("PRESS-001", "Pressure"),
                ("RAIN-001", "Rainfall"),
                ("VIB-001", "Vibration"),
                ("VIB-002", "Vibration"),
                ("VIB-003", "Vibration"),
                ("TRAFFIC-001", "Traffic")
            };
            
            foreach (var (id, type) in defaultSensors)
            {
                var config = new SensorConfiguration
                {
                    SensorId = id,
                    SensorType = type,
                    Location = "默认位置",
                    Status = SensorState.Online
                };
                
                var generator = CreateSensorGenerator(config);
                if (generator != null)
                {
                    _sensorGenerators.Add(generator);
                    _sensorStatuses[id] = new SensorStatusInfo
                    {
                        SensorId = id,
                        SensorType = type,
                        State = SensorState.Online,
                        LastUpdated = DateTime.Now
                    };
                }
            }
            
            Console.WriteLine($"已初始化 {_sensorGenerators.Count} 个默认传感器生成器");
        }

        private void InitializeDefaultParameters()
        {
            _bridgeParameters = new BridgeParameters
            {
                Length = 500,
                Width = 20,
                NaturalFrequency = 2.5,
                DampingRatio = 0.02,
                ThermalExpansion = 1.2e-5,
                RoughnessCoeff = 0.5
            };

            _environmentParameters = new EnvironmentParameters();
            _vehicleParameters = new VehicleParameters();

            _simulator = new RealisticBridgeVibrationSimulator(_bridgeParameters);
        }

        public void Start()
        {
            if (_isRunning) return;

            lock (_lockObject)
            {
                if (_isRunning) return;

                _isRunning = true;
                _startTime = DateTime.Now;
                _dataGeneratedCount = 0;
                _lastAnomaly = null;

                // 启动定时生成数据（每100ms生成一次）
                _generationTimer = new Timer(OnGenerationTimerTick, null, 0, 100);
                
                // 启动定期刷新传感器列表（每5分钟）
                if (_currentBridgeId > 0)
                {
                    _refreshTimer = new Timer(OnRefreshTimerTick, null, _refreshInterval, _refreshInterval);
                    Console.WriteLine($"已启动传感器列表定期刷新（每5分钟）");
                }

                Console.WriteLine($"传感器模拟器已启动，当前有 {_sensorGenerators.Count} 个传感器在运行");
            }
        }

        public void Stop()
        {
            lock (_lockObject)
            {
                if (!_isRunning) return;

                _isRunning = false;
                _generationTimer?.Dispose();
                _generationTimer = null;
                
                // 停止刷新定时器
                _refreshTimer?.Dispose();
                _refreshTimer = null;

                Console.WriteLine("传感器模拟器已停止");
            }
        }

        private void OnGenerationTimerTick(object? state)
        {
            if (!_isRunning) return;

            try
            {
                // 更新环境参数渐变
                UpdateEnvironmentTransition();
                
                // 生成所有传感器的数据
                var sensorDataList = GenerateAllSensorData();

                // 发送到WebSocket
                if (sensorDataList.Count > 0)
                {
                    _ = SensorWebSocketMiddleware.BroadcastSensorDataAsync(sensorDataList);
                    _webSocketService?.SendDataToWebSocket(sensorDataList);
                }

                Interlocked.Increment(ref _dataGeneratedCount);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"数据生成错误: {ex.Message}");
            }
        }
        
        /// <summary>
        /// 定期刷新传感器列表回调
        /// </summary>
        private async void OnRefreshTimerTick(object? state)
        {
            if (!_isRunning || _currentBridgeId <= 0) return;

            try
            {
                Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 正在刷新传感器列表...");
                
                // 从后端重新加载传感器列表
                var sensorsLoaded = await _configManager.LoadSensorsAsync(_currentBridgeId);
                
                if (sensorsLoaded)
                {
                    // 获取当前传感器列表
                    var currentSensors = _configManager.Sensors.ToList();
                    
                    lock (_lockObject)
                    {
                        // 检查是否有新增或删除的传感器
                        var currentIds = currentSensors.Select(s => s.SensorId).ToHashSet();
                        var existingIds = _sensorGenerators.Select(g => g.SensorId).ToHashSet();
                        
                        // 新增的传感器
                        var addedSensors = currentSensors.Where(s => !existingIds.Contains(s.SensorId)).ToList();
                        // 删除的传感器
                        var removedIds = existingIds.Where(id => !currentIds.Contains(id)).ToList();
                        
                        if (addedSensors.Count > 0 || removedIds.Count > 0)
                        {
                            Console.WriteLine($"检测到传感器变化：新增 {addedSensors.Count} 个，删除 {removedIds.Count} 个");
                            
                            // 重新初始化所有生成器
                            InitializeSensorGenerators();
                            
                            Console.WriteLine($"传感器列表已刷新，当前有 {_sensorGenerators.Count} 个传感器在运行");
                        }
                        else
                        {
                            Console.WriteLine("传感器列表无变化");
                        }
                    }
                }
                else
                {
                    Console.WriteLine("刷新传感器列表失败");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"刷新传感器列表时发生错误: {ex.Message}");
            }
        }
        
        /// <summary>
        /// 生成所有传感器的数据
        /// </summary>
        public List<object> GenerateAllSensorData()
        {
            var sensorDataList = new List<object>();
            
            lock (_lockObject)
            {
                // 生成每个在线传感器的数据
                foreach (var generator in _sensorGenerators)
                {
                    try
                    {
                        // 检查传感器状态
                        if (_sensorStatuses.TryGetValue(generator.SensorId, out var status) 
                            && status.State == SensorState.Online)
                        {
                            var data = generator.GenerateData();
                            sensorDataList.Add(data);
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"传感器 {generator.SensorId} 数据生成错误: {ex.Message}");
                        // 更新传感器状态为故障
                        if (_sensorStatuses.ContainsKey(generator.SensorId))
                        {
                            _sensorStatuses[generator.SensorId].State = SensorState.Fault;
                            _sensorStatuses[generator.SensorId].ErrorMessage = ex.Message;
                            _sensorStatuses[generator.SensorId].LastUpdated = DateTime.Now;
                        }
                    }
                }
            }
            
            return sensorDataList;
        }
        
        /// <summary>
        /// 添加新传感器
        /// </summary>
        public async Task<bool> AddSensorAsync(SensorConfiguration sensor)
        {
            if (_currentBridgeId == 0)
            {
                Console.WriteLine("错误: 未选择桥梁，无法添加传感器。请先加载桥梁配置。");
                return false;
            }
            
            // 检查传感器ID是否已存在
            if (_configManager.Sensors.Any(s => s.SensorId == sensor.SensorId))
            {
                Console.WriteLine($"错误: 传感器 {sensor.SensorId} 已存在");
                return false;
            }
            
            // 添加到后端
            var success = await _configManager.AddSensorAsync(sensor, _currentBridgeId);
            if (success)
            {
                // 添加到本地生成器列表（不需要重新初始化所有生成器）
                lock (_lockObject)
                {
                    var generator = CreateSensorGenerator(sensor);
                    if (generator != null)
                    {
                        _sensorGenerators.Add(generator);
                        _sensorStatuses[sensor.SensorId] = new SensorStatusInfo
                        {
                            SensorId = sensor.SensorId,
                            SensorType = sensor.SensorType,
                            State = SensorState.Online,
                            LastUpdated = DateTime.Now
                        };
                        Console.WriteLine($"传感器 {sensor.SensorId} 已添加并激活，当前共有 {_sensorGenerators.Count} 个传感器");
                    }
                }
            }
            
            return success;
        }
        
        /// <summary>
        /// 删除传感器
        /// </summary>
        public async Task<bool> RemoveSensorAsync(string sensorId)
        {
            // 从后端删除
            var success = await _configManager.RemoveSensorAsync(sensorId);
            if (success)
            {
                // 从本地生成器列表中移除
                lock (_lockObject)
                {
                    var generator = _sensorGenerators.FirstOrDefault(g => g.SensorId == sensorId);
                    if (generator != null)
                    {
                        _sensorGenerators.Remove(generator);
                        Console.WriteLine($"传感器 {sensorId} 已从生成器中移除");
                    }
                    
                    if (_sensorStatuses.ContainsKey(sensorId))
                    {
                        _sensorStatuses.Remove(sensorId);
                    }
                    
                    Console.WriteLine($"传感器 {sensorId} 已删除，当前剩余 {_sensorGenerators.Count} 个传感器");
                }
            }
            
            return success;
        }
        
        /// <summary>
        /// 切换传感器状态（在线/离线）
        /// </summary>
        public bool ToggleSensorStatus(string sensorId)
        {
            lock (_lockObject)
            {
                if (!_sensorStatuses.ContainsKey(sensorId))
                {
                    Console.WriteLine($"错误: 传感器 {sensorId} 不存在");
                    return false;
                }
                
                var status = _sensorStatuses[sensorId];
                if (status.State == SensorState.Online)
                {
                    status.State = SensorState.Offline;
                    Console.WriteLine($"传感器 {sensorId} 已设置为离线");
                }
                else if (status.State == SensorState.Offline || status.State == SensorState.Fault)
                {
                    status.State = SensorState.Online;
                    Console.WriteLine($"传感器 {sensorId} 已设置为在线");
                }
                
                status.LastUpdated = DateTime.Now;
                return true;
            }
        }
        
        /// <summary>
        /// 处理传感器命令
        /// </summary>
        public string ProcessSensorCommand(SensorCommand command)
        {
            if (string.IsNullOrEmpty(command.SensorId))
            {
                return "错误: 传感器ID不能为空";
            }
            
            if (!_sensorStatuses.ContainsKey(command.SensorId))
            {
                return $"错误: 传感器 {command.SensorId} 不存在";
            }
            
            var status = _sensorStatuses[command.SensorId];
            
            switch (command.Command.ToLower())
            {
                case "打开传感器":
                case "开启传感器":
                    status.State = SensorState.Online;
                    status.ErrorMessage = null;
                    status.LastUpdated = DateTime.Now;
                    return $"传感器 {command.SensorId} 已打开";
                    
                case "关闭传感器":
                    status.State = SensorState.Closed;
                    status.ErrorMessage = null;
                    status.LastUpdated = DateTime.Now;
                    return $"传感器 {command.SensorId} 已关闭";
                    
                case "与传感器断开连接":
                    status.State = SensorState.Offline;
                    status.ErrorMessage = null;
                    status.LastUpdated = DateTime.Now;
                    return $"传感器 {command.SensorId} 已断开连接";
                    
                case "与传感器重新连接":
                    status.State = SensorState.Online;
                    status.ErrorMessage = null;
                    status.LastUpdated = DateTime.Now;
                    return $"传感器 {command.SensorId} 已重新连接";
                    
                default:
                    return $"错误: 未知命令 {command.Command}";
            }
        }
        
        /// <summary>
        /// 获取所有传感器状态
        /// </summary>
        public List<SensorStatusInfo> GetAllSensorStatuses()
        {
            lock (_lockObject)
            {
                return _sensorStatuses.Values.ToList();
            }
        }
        
        /// <summary>
        /// 获取单个传感器状态
        /// </summary>
        public SensorStatusInfo? GetSensorStatus(string sensorId)
        {
            if (_sensorStatuses.TryGetValue(sensorId, out var status))
            {
                return status;
            }
            return null;
        }

        public VibrationData GenerateData()
        {
            var data = _simulator.GenerateRealtimeData();

            // 应用异常状态
            ApplyAnomalyToData(data);

            lock (_lockObject)
            {
                _latestData = data;
                _dataHistory.Add(data);

                // 保持历史数据在限制范围内
                if (_dataHistory.Count > MaxHistorySize)
                {
                    _dataHistory.RemoveAt(0);
                }
            }

            return data;
        }

        public void UpdateBridgeParameters(BridgeParameters parameters)
        {
            _bridgeParameters = parameters ?? new BridgeParameters();
            
            // 保存当前环境参数
            var savedEnvParams = new EnvironmentParameters
            {
                Temperature = _environmentParameters.Temperature,
                Humidity = _environmentParameters.Humidity,
                WindSpeed = _environmentParameters.WindSpeed,
                Pressure = _environmentParameters.Pressure,
                IsRaining = _environmentParameters.IsRaining,
                RainIntensity = _environmentParameters.RainIntensity
            };
            
            // 创建新的模拟器实例
            _simulator = new RealisticBridgeVibrationSimulator(_bridgeParameters);
            
            // 恢复环境参数
            _environmentParameters = savedEnvParams;
            _simulator.SetCustomEnvironment(
                savedEnvParams.Temperature,
                savedEnvParams.Humidity,
                savedEnvParams.WindSpeed,
                savedEnvParams.Pressure,
                savedEnvParams.IsRaining,
                savedEnvParams.RainIntensity
            );
            
            Console.WriteLine("桥梁参数已更新，环境参数已保留");
        }

        // 参数渐变目标值
        private EnvironmentParameters? _targetEnvironmentParams;
        private DateTime? _envTransitionStartTime;
        private readonly TimeSpan _envTransitionDuration = TimeSpan.FromSeconds(5); // 5秒渐变时间

        public void UpdateEnvironmentParameters(EnvironmentParameters parameters)
        {
            if (parameters == null) return;
            
            // 设置目标参数和渐变开始时间
            _targetEnvironmentParams = parameters;
            _envTransitionStartTime = DateTime.Now;
            
            Console.WriteLine($"环境参数渐变开始: 目标温度={parameters.Temperature}°C, 湿度={parameters.Humidity}%, 风速={parameters.WindSpeed}m/s");
        }

        /// <summary>
        /// 更新环境参数渐变
        /// </summary>
        private void UpdateEnvironmentTransition()
        {
            if (_targetEnvironmentParams == null || !_envTransitionStartTime.HasValue) return;
            
            var elapsed = DateTime.Now - _envTransitionStartTime.Value;
            var progress = Math.Min(1.0, elapsed.TotalSeconds / _envTransitionDuration.TotalSeconds);
            
            // 使用缓动函数使变化更自然
            var easedProgress = EaseInOutCubic(progress);
            
            // 插值计算当前参数
            _environmentParameters.Temperature = Lerp(_environmentParameters.Temperature, _targetEnvironmentParams.Temperature, easedProgress);
            _environmentParameters.Humidity = Lerp(_environmentParameters.Humidity, _targetEnvironmentParams.Humidity, easedProgress);
            _environmentParameters.WindSpeed = Lerp(_environmentParameters.WindSpeed, _targetEnvironmentParams.WindSpeed, easedProgress);
            _environmentParameters.Pressure = Lerp(_environmentParameters.Pressure, _targetEnvironmentParams.Pressure, easedProgress);
            
            // 降雨状态在进度超过50%时切换
            if (progress > 0.5)
            {
                _environmentParameters.IsRaining = _targetEnvironmentParams.IsRaining;
                _environmentParameters.RainIntensity = _targetEnvironmentParams.RainIntensity;
            }
            
            // 更新模拟器环境
            _simulator.SetCustomEnvironment(
                _environmentParameters.Temperature,
                _environmentParameters.Humidity,
                _environmentParameters.WindSpeed,
                _environmentParameters.Pressure,
                _environmentParameters.IsRaining,
                _environmentParameters.RainIntensity
            );
            
            // 渐变完成
            if (progress >= 1.0)
            {
                Console.WriteLine($"环境参数渐变完成: 温度={_environmentParameters.Temperature:F1}°C, 湿度={_environmentParameters.Humidity:F1}%, 风速={_environmentParameters.WindSpeed:F1}m/s");
                _targetEnvironmentParams = null;
                _envTransitionStartTime = null;
            }
        }

        /// <summary>
        /// 线性插值
        /// </summary>
        private double Lerp(double start, double end, double t)
        {
            return start + (end - start) * t;
        }

        /// <summary>
        /// 三次缓动函数
        /// </summary>
        private double EaseInOutCubic(double t)
        {
            return t < 0.5 ? 4 * t * t * t : 1 - Math.Pow(-2 * t + 2, 3) / 2;
        }

        public void UpdateSceneMode(SceneMode mode)
        {
            _currentMode = mode;
            ApplySceneMode(mode);
            Console.WriteLine($"场景模式已切换为: {mode}");
        }

        private void ApplySceneMode(SceneMode mode)
        {
            switch (mode)
            {
                case SceneMode.NormalTraffic:
                    _vehicleParameters.TrafficIntensity = 1.0;
                    _vehicleParameters.CarRatio = 0.60;
                    _vehicleParameters.TruckRatio = 0.25;
                    _vehicleParameters.HeavyTruckRatio = 0.15;
                    _vehicleParameters.AverageSpeed = 60;
                    _environmentParameters.WindSpeed = 5;
                    _environmentParameters.Temperature = 20;
                    _environmentParameters.Humidity = 60;
                    _environmentParameters.IsRaining = false;
                    _environmentParameters.RainIntensity = 0;
                    break;
                    
                case SceneMode.PeakHours:
                    _vehicleParameters.TrafficIntensity = 3.0;
                    _vehicleParameters.CarRatio = 0.55;
                    _vehicleParameters.TruckRatio = 0.28;
                    _vehicleParameters.HeavyTruckRatio = 0.17;
                    _vehicleParameters.AverageSpeed = 45;
                    _environmentParameters.WindSpeed = 3;
                    _environmentParameters.Temperature = 25;
                    _environmentParameters.Humidity = 70;
                    _environmentParameters.IsRaining = false;
                    _environmentParameters.RainIntensity = 0;
                    break;
                    
                case SceneMode.LateNight:
                    _vehicleParameters.TrafficIntensity = 0.3;
                    _vehicleParameters.CarRatio = 0.45;
                    _vehicleParameters.TruckRatio = 0.30;
                    _vehicleParameters.HeavyTruckRatio = 0.25;
                    _vehicleParameters.AverageSpeed = 70;
                    _environmentParameters.WindSpeed = 2;
                    _environmentParameters.Temperature = 15;
                    _environmentParameters.Humidity = 50;
                    _environmentParameters.IsRaining = false;
                    _environmentParameters.RainIntensity = 0;
                    break;
                    
                case SceneMode.StrongWind:
                    _vehicleParameters.TrafficIntensity = 0.8;
                    _vehicleParameters.CarRatio = 0.60;
                    _vehicleParameters.TruckRatio = 0.25;
                    _vehicleParameters.HeavyTruckRatio = 0.15;
                    _vehicleParameters.AverageSpeed = 50;
                    _environmentParameters.WindSpeed = 20;
                    _environmentParameters.Temperature = 18;
                    _environmentParameters.Humidity = 55;
                    _environmentParameters.IsRaining = false;
                    _environmentParameters.RainIntensity = 0;
                    break;
                    
                case SceneMode.HighTemperature:
                    _vehicleParameters.TrafficIntensity = 0.5;
                    _vehicleParameters.CarRatio = 0.62;
                    _vehicleParameters.TruckRatio = 0.23;
                    _vehicleParameters.HeavyTruckRatio = 0.15;
                    _vehicleParameters.AverageSpeed = 55;
                    _environmentParameters.WindSpeed = 2;
                    _environmentParameters.Temperature = 35;
                    _environmentParameters.Humidity = 40;
                    _environmentParameters.IsRaining = false;
                    _environmentParameters.RainIntensity = 0;
                    break;
                    
                case SceneMode.Rainy:
                    _vehicleParameters.TrafficIntensity = 0.6;
                    _vehicleParameters.CarRatio = 0.58;
                    _vehicleParameters.TruckRatio = 0.25;
                    _vehicleParameters.HeavyTruckRatio = 0.17;
                    _vehicleParameters.AverageSpeed = 42;
                    _environmentParameters.IsRaining = true;
                    _environmentParameters.RainIntensity = 30;
                    _environmentParameters.WindSpeed = 8;
                    _environmentParameters.Temperature = 22;
                    _environmentParameters.Humidity = 85;
                    break;
                    
                case SceneMode.Earthquake:
                    _vehicleParameters.TrafficIntensity = 0.2;
                    _environmentParameters.WindSpeed = 0;
                    _environmentParameters.Temperature = 20;
                    _environmentParameters.Humidity = 60;
                    _environmentParameters.IsRaining = false;
                    break;
                    
                case SceneMode.Overload:
                    _vehicleParameters.TrafficIntensity = 2.0;
                    _vehicleParameters.CarRatio = 0.20;
                    _vehicleParameters.TruckRatio = 0.30;
                    _vehicleParameters.HeavyTruckRatio = 0.50;
                    _vehicleParameters.AverageSpeed = 38;
                    _environmentParameters.WindSpeed = 3;
                    _environmentParameters.Temperature = 20;
                    _environmentParameters.Humidity = 60;
                    _environmentParameters.IsRaining = false;
                    _environmentParameters.RainIntensity = 0;
                    break;
                    
                case SceneMode.VehicleAccident:
                    _vehicleParameters.TrafficIntensity = 0.1;
                    _environmentParameters.WindSpeed = 2;
                    _environmentParameters.Temperature = 20;
                    _environmentParameters.Humidity = 60;
                    _environmentParameters.IsRaining = false;
                    break;
                    
                case SceneMode.Custom:
                    // 自定义模式，不做任何改变，保持当前参数
                    return;
            }
            
            // 将更新后的参数传递给模拟器
            _simulator.SetCustomEnvironment(
                _environmentParameters.Temperature,
                _environmentParameters.Humidity,
                _environmentParameters.WindSpeed,
                _environmentParameters.Pressure,
                _environmentParameters.IsRaining,
                _environmentParameters.RainIntensity
            );
            
            _simulator.SetCustomVehicleParameters(_vehicleParameters);
        }

        public void UpdateVehicleParameters(VehicleParameters parameters)
        {
            _vehicleParameters = parameters ?? new VehicleParameters();
            
            // 将交通强度传递给模拟器
            _simulator.SetCustomVehicleParameters(_vehicleParameters);
            
            Console.WriteLine($"车辆参数已更新: 交通强度={_vehicleParameters.TrafficIntensity}");
        }

        public void SetStructuralDamage(double damage)
        {
            var normalizedDamage = Math.Max(0, Math.Min(1, damage));
            _simulator.SetStructuralDamage(normalizedDamage);
            Console.WriteLine($"结构损伤程度设置为: {normalizedDamage:P0}");
        }

        // 当前激活的异常状态
        private AnomalyType _currentAnomaly = AnomalyType.ClearAll;
        private DateTime? _anomalyStartTime;
        private readonly Dictionary<AnomalyType, TimeSpan> _anomalyDurations = new Dictionary<AnomalyType, TimeSpan>
        {
            [AnomalyType.SensorFault] = TimeSpan.FromSeconds(30),
            [AnomalyType.OverloadWarning] = TimeSpan.FromSeconds(60),
            [AnomalyType.ResonanceWarning] = TimeSpan.FromSeconds(45),
            [AnomalyType.StructuralDamage] = TimeSpan.MaxValue, // 结构损伤需要手动清除
            [AnomalyType.ClearAll] = TimeSpan.Zero
        };
        
        // 结构损伤异常前的原始损伤值
        private double _originalStructuralDamageBeforeAnomaly = 0.0;

        public void TriggerAnomaly(AnomalyType anomaly)
        {
            // 保存之前的异常类型，用于判断是否需要恢复结构损伤
            var previousAnomaly = _currentAnomaly;
            
            _currentAnomaly = anomaly;
            _anomalyStartTime = DateTime.Now;

            switch (anomaly)
            {
                case AnomalyType.SensorFault:
                    _lastAnomaly = "传感器故障";
                    break;

                case AnomalyType.OverloadWarning:
                    _lastAnomaly = "超载警告";
                    break;

                case AnomalyType.ResonanceWarning:
                    _lastAnomaly = "共振警报";
                    break;

                case AnomalyType.StructuralDamage:
                    _lastAnomaly = "结构损伤检测";
                    // 保存原始损伤值
                    _originalStructuralDamageBeforeAnomaly = _simulator?.GetStructuralDamage() ?? 0.0;
                    SetStructuralDamage(0.3);
                    break;

                case AnomalyType.ClearAll:
                    // 如果是清除结构损伤异常，恢复原始损伤值
                    if (previousAnomaly == AnomalyType.StructuralDamage)
                    {
                        SetStructuralDamage(_originalStructuralDamageBeforeAnomaly);
                        Console.WriteLine($"结构损伤已恢复至原始值: {_originalStructuralDamageBeforeAnomaly:P0}");
                    }
                    _lastAnomaly = null;
                    _anomalyStartTime = null;
                    break;
            }

            Console.WriteLine($"异常事件触发: {_lastAnomaly}，持续时间: {_anomalyDurations[anomaly].TotalSeconds}秒");
        }

        /// <summary>
        /// 检查并应用异常状态到振动数据
        /// </summary>
        private void ApplyAnomalyToData(VibrationData data)
        {
            // 检查异常是否已过期
            if (_currentAnomaly != AnomalyType.ClearAll && _anomalyStartTime.HasValue)
            {
                var duration = _anomalyDurations[_currentAnomaly];
                if (duration != TimeSpan.MaxValue && DateTime.Now - _anomalyStartTime.Value > duration)
                {
                    // 如果是结构损伤异常过期，恢复原始损伤值
                    if (_currentAnomaly == AnomalyType.StructuralDamage)
                    {
                        SetStructuralDamage(_originalStructuralDamageBeforeAnomaly);
                        Console.WriteLine($"结构损伤异常已过期，恢复至原始值: {_originalStructuralDamageBeforeAnomaly:P0}");
                    }
                    
                    // 异常已过期，自动清除
                    _currentAnomaly = AnomalyType.ClearAll;
                    _anomalyStartTime = null;
                    _lastAnomaly = null;
                    Console.WriteLine("异常状态已自动清除");
                }
            }

            // 应用异常效果
            switch (_currentAnomaly)
            {
                case AnomalyType.SensorFault:
                    data.SensorStatus = "FAULT";
                    data.AccelerationX = data.AccelerationY = data.AccelerationZ = 0;
                    data.Displacement = 0;
                    data.Strain = 0;
                    break;

                case AnomalyType.OverloadWarning:
                    data.SensorStatus = "OVERLOAD_WARNING";
                    data.AccelerationZ *= 1.5;
                    data.Displacement *= 1.3;
                    data.Strain *= 1.4;
                    break;

                case AnomalyType.ResonanceWarning:
                    data.SensorStatus = "RESONANCE_WARNING";
                    // 增加振动幅度
                    data.AccelerationX *= 1.3;
                    data.AccelerationY *= 1.3;
                    data.AccelerationZ *= 1.5;
                    break;

                case AnomalyType.StructuralDamage:
                    data.SensorStatus = "DAMAGE_DETECTED";
                    break;

                default:
                    data.SensorStatus = "NORMAL";
                    break;
            }
        }

        public SimulationStatus GetStatus()
        {
            var statuses = _sensorStatuses.Values.ToList();

            return new SimulationStatus
            {
                IsRunning = _isRunning,
                CurrentMode = _currentMode,
                StartTime = _startTime,
                DataGeneratedCount = _dataGeneratedCount,
                CurrentStructuralDamage = _simulator?.GetStructuralDamage() ?? 0.0,
                CurrentVehicleCount = _simulator?.GetCurrentVehicleCount() ?? 0,
                LastAnomaly = _lastAnomaly,
                CurrentBridgeId = _currentBridgeId,
                TotalSensorCount = statuses.Count,
                OnlineSensorCount = statuses.Count(x => x.State == SensorState.Online),
                OfflineSensorCount = statuses.Count(x => x.State == SensorState.Offline),
                FaultSensorCount = statuses.Count(x => x.State == SensorState.Fault),
                ClosedSensorCount = statuses.Count(x => x.State == SensorState.Closed),
                IsWebSocketConnected = _webSocketService?.IsConnected ?? false
            };
        }

        public SimulationParameters GetParameters()
        {
            return new SimulationParameters
            {
                Bridge = _bridgeParameters,
                Environment = _environmentParameters,
                Vehicle = _vehicleParameters,
                Mode = _currentMode
            };
        }
    }
}
