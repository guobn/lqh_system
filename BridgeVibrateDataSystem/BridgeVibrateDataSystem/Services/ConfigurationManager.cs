using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using BridgeVibrateDataSystem.Models.Simulation;
using BridgeVibrateDataSystem.Models.Sensor;

namespace BridgeVibrateDataSystem.Services
{
    /// <summary>
    /// 配置管理器 - 从后端API获取桥梁和传感器配置
    /// </summary>
    public class ConfigurationManager
    {
        private readonly HttpClient _httpClient;
        private string _backendUrl = "http://localhost:5103/api";
        
        // 当前桥梁配置
        public BridgeParameters CurrentBridge { get; private set; }
        
        // 当前传感器列表
        public List<SensorConfiguration> Sensors { get; private set; } = new List<SensorConfiguration>();
        
        // 传感器类型映射
        public Dictionary<string, SensorTypeInfo> SensorTypes { get; private set; } = new Dictionary<string, SensorTypeInfo>();

        public ConfigurationManager()
        {
            _httpClient = new HttpClient();
            _httpClient.Timeout = TimeSpan.FromSeconds(10);
            
            // 初始化默认桥梁参数
            CurrentBridge = new BridgeParameters
            {
                Length = 500,
                Width = 20,
                NaturalFrequency = 2.5,
                DampingRatio = 0.02,
                ThermalExpansion = 1.2e-5,
                RoughnessCoeff = 0.5
            };
            
            // 初始化默认传感器类型
            InitializeDefaultSensorTypes();
        }

        /// <summary>
        /// 设置后端API地址
        /// </summary>
        public void SetBackendUrl(string url)
        {
            _backendUrl = url.TrimEnd('/');
        }

        /// <summary>
        /// 从后端加载桥梁列表
        /// </summary>
        public async Task<List<BridgeInfo>> LoadBridgesAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_backendUrl}/bridge");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    var result = JsonSerializer.Deserialize<ApiResponse<List<BridgeInfo>>>(json, options);
                    
                    if (result?.Success == true && result.Data != null)
                    {
                        Console.WriteLine($"成功加载 {result.Data.Count} 座桥梁信息");
                        return result.Data;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"加载桥梁列表失败: {ex.Message}");
            }
            
            return new List<BridgeInfo>();
        }

        /// <summary>
        /// 从后端加载指定桥梁的详细信息
        /// </summary>
        public async Task<bool> LoadBridgeDetailsAsync(int bridgeId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_backendUrl}/bridge/{bridgeId}");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    var result = JsonSerializer.Deserialize<ApiResponse<BridgeDetails>>(json, options);
                    
                    if (result?.Success == true && result.Data != null)
                    {
                        // 更新桥梁参数
                        CurrentBridge = new BridgeParameters
                        {
                            Length = result.Data.Length,
                            Width = result.Data.Width,
                            NaturalFrequency = result.Data.NaturalFrequency,
                            DampingRatio = result.Data.DampingRatio,
                            ThermalExpansion = result.Data.ThermalExpansion,
                            RoughnessCoeff = result.Data.RoughnessCoeff
                        };
                        
                        Console.WriteLine($"已加载桥梁: {result.Data.BridgeName}");
                        Console.WriteLine($"  长度: {CurrentBridge.Length}m, 宽度: {CurrentBridge.Width}m");
                        Console.WriteLine($"  自振频率: {CurrentBridge.NaturalFrequency}Hz, 阻尼比: {CurrentBridge.DampingRatio}");
                        
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"加载桥梁详情失败: {ex.Message}");
            }
            
            return false;
        }

        /// <summary>
        /// 从后端加载传感器列表
        /// </summary>
        public async Task<bool> LoadSensorsAsync(int bridgeId)
        {
            try
            {
                // 使用查询参数调用后端API: /api/sensor?bridgeId={bridgeId}
                var response = await _httpClient.GetAsync($"{_backendUrl}/sensor?bridgeId={bridgeId}");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"传感器API响应: {json.Substring(0, Math.Min(200, json.Length))}...");
                    
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    var result = JsonSerializer.Deserialize<ApiResponse<List<SensorInfo>>>(json, options);
                    
                    if (result?.Success == true && result.Data != null)
                    {
                        Sensors.Clear();
                        
                        foreach (var sensorInfo in result.Data)
                        {
                            // 从SensorType对象中获取类型名称
                            string sensorTypeName = sensorInfo.SensorType?.TypeName ?? "Unknown";
                            
                            var sensorConfig = new SensorConfiguration
                            {
                                SensorId = sensorInfo.SensorCode,
                                SensorType = MapSensorType(sensorTypeName),
                                Location = sensorInfo.Location,
                                MinRange = sensorInfo.MinRange,
                                MaxRange = sensorInfo.MaxRange,
                                SampleRate = sensorInfo.SampleRate,
                                Status = sensorInfo.Status == "Active" ? SensorState.Online : SensorState.Offline,
                                BackendSensorId = sensorInfo.SensorId
                            };
                            
                            Sensors.Add(sensorConfig);
                            Console.WriteLine($"  加载传感器: {sensorConfig.SensorId} - {sensorConfig.SensorType}");
                        }
                        
                        Console.WriteLine($"成功加载 {Sensors.Count} 个传感器");
                        return true;
                    }
                    else
                    {
                        Console.WriteLine($"API返回成功但数据为空或Success=false");
                    }
                }
                else
                {
                    Console.WriteLine($"传感器API调用失败: {response.StatusCode}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"加载传感器列表失败: {ex.Message}");
            }
            
            return false;
        }

        /// <summary>
        /// 添加新传感器到后端
        /// </summary>
        public async Task<bool> AddSensorAsync(SensorConfiguration sensor, int bridgeId)
        {
            try
            {
                var createRequest = new CreateSensorRequest
                {
                    SensorCode = sensor.SensorId,
                    SensorTypeId = GetSensorTypeId(sensor.SensorType),
                    BridgeId = bridgeId,
                    Location = sensor.Location,
                    MinRange = sensor.MinRange,
                    MaxRange = sensor.MaxRange,
                    SampleRate = sensor.SampleRate,
                    Status = "Active"
                };
                
                var json = JsonSerializer.Serialize(createRequest);
                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
                
                var response = await _httpClient.PostAsync($"{_backendUrl}/sensor", content);
                
                if (response.IsSuccessStatusCode)
                {
                    var responseJson = await response.Content.ReadAsStringAsync();
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    var result = JsonSerializer.Deserialize<ApiResponse<SensorInfo>>(responseJson, options);
                    
                    if (result?.Success == true && result.Data != null)
                    {
                        sensor.BackendSensorId = result.Data.SensorId;
                        Sensors.Add(sensor);
                        Console.WriteLine($"传感器 {sensor.SensorId} 已添加到后端");
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"添加传感器失败: {ex.Message}");
            }
            
            return false;
        }

        /// <summary>
        /// 从后端删除传感器
        /// </summary>
        public async Task<bool> RemoveSensorAsync(string sensorId)
        {
            var sensor = Sensors.FirstOrDefault(s => s.SensorId == sensorId);
            if (sensor == null) return false;
            
            try
            {
                var response = await _httpClient.DeleteAsync($"{_backendUrl}/sensor/{sensor.BackendSensorId}");
                
                if (response.IsSuccessStatusCode)
                {
                    Sensors.Remove(sensor);
                    Console.WriteLine($"传感器 {sensorId} 已从后端删除");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"删除传感器失败: {ex.Message}");
            }
            
            return false;
        }

        /// <summary>
        /// 更新传感器状态
        /// </summary>
        public async Task<bool> UpdateSensorStatusAsync(string sensorId, string status)
        {
            var sensor = Sensors.FirstOrDefault(s => s.SensorId == sensorId);
            if (sensor == null) return false;
            
            try
            {
                var updateRequest = new UpdateSensorRequest
                {
                    Status = status
                };
                
                var json = JsonSerializer.Serialize(updateRequest);
                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
                
                var response = await _httpClient.PutAsync($"{_backendUrl}/sensor/{sensor.BackendSensorId}/status", content);
                
                if (response.IsSuccessStatusCode)
                {
                    sensor.Status = status == "Active" ? SensorState.Online : SensorState.Offline;
                    Console.WriteLine($"传感器 {sensorId} 状态已更新为 {status}");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"更新传感器状态失败: {ex.Message}");
            }
            
            return false;
        }

        /// <summary>
        /// 获取传感器配置列表（用于生成器初始化）
        /// </summary>
        public List<ISensorDataGenerator> CreateSensorGenerators(
            RealisticBridgeVibrationSimulator simulator,
            EnvironmentParameters envParams,
            VehicleParameters vehicleParams)
        {
            var generators = new List<ISensorDataGenerator>();
            
            foreach (var sensor in Sensors.Where(s => s.Status == SensorState.Online))
            {
                ISensorDataGenerator generator = sensor.SensorType switch
                {
                    "Temperature" => new TemperatureSensorGenerator(sensor.SensorId, envParams),
                    "Humidity" => new HumiditySensorGenerator(sensor.SensorId, envParams),
                    "WindSpeed" => new WindSpeedSensorGenerator(sensor.SensorId, envParams),
                    "Pressure" => new PressureSensorGenerator(sensor.SensorId, envParams),
                    "Vibration" => new VibrationSensorGenerator(sensor.SensorId, simulator),
                    "Traffic" => new TrafficSensorGenerator(sensor.SensorId, vehicleParams, simulator),
                    _ => null
                };
                
                if (generator != null)
                {
                    generators.Add(generator);
                }
            }
            
            // 如果没有从后端加载到传感器，使用默认配置
            if (generators.Count == 0)
            {
                Console.WriteLine("使用默认传感器配置");
                generators = CreateDefaultGenerators(simulator, envParams, vehicleParams);
            }
            
            return generators;
        }

        /// <summary>
        /// 创建默认传感器生成器
        /// </summary>
        private List<ISensorDataGenerator> CreateDefaultGenerators(
            RealisticBridgeVibrationSimulator simulator,
            EnvironmentParameters envParams,
            VehicleParameters vehicleParams)
        {
            return new List<ISensorDataGenerator>
            {
                new TemperatureSensorGenerator("TEMP-001", envParams),
                new TemperatureSensorGenerator("TEMP-002", envParams),
                new HumiditySensorGenerator("HUM-001", envParams),
                new WindSpeedSensorGenerator("WIND-001", envParams),
                new PressureSensorGenerator("PRESS-001", envParams),
                new VibrationSensorGenerator("VIB-001", simulator),
                new VibrationSensorGenerator("VIB-002", simulator),
                new VibrationSensorGenerator("VIB-003", simulator),
                new TrafficSensorGenerator("TRAFFIC-001", vehicleParams, simulator)
            };
        }

        /// <summary>
        /// 映射传感器类型名称
        /// </summary>
        private string MapSensorType(string backendType)
        {
            return backendType?.ToLower() switch
            {
                "温度传感器" or "temperature" => "Temperature",
                "湿度传感器" or "humidity" => "Humidity",
                "风速传感器" or "windspeed" => "WindSpeed",
                "风向传感器" or "winddirection" => "WindSpeed",
                "气压传感器" or "pressure" => "Pressure",
                "振动传感器" or "vibration" or "加速度传感器" => "Vibration",
                "位移传感器" or "displacement" => "Displacement",
                "应变传感器" or "strain" => "Strain",
                "降雨量传感器" or "rainfall" => "Rainfall",
                "交通流量传感器" or "trafficflow" => "Traffic",
                "车速传感器" or "vehiclespeed" => "Traffic",
                "交通强度传感器" or "trafficintensity" => "Traffic",
                "交通传感器" or "traffic" => "Traffic",
                _ => "Unknown"
            };
        }

        /// <summary>
        /// 获取传感器类型ID
        /// </summary>
        private int GetSensorTypeId(string sensorType)
        {
            return sensorType switch
            {
                "Temperature" => 1,
                "Humidity" => 2,
                "WindSpeed" => 3,
                "Pressure" => 4,
                "Vibration" => 5,
                "Traffic" => 6,
                _ => 1
            };
        }

        /// <summary>
        /// 初始化默认传感器类型
        /// </summary>
        private void InitializeDefaultSensorTypes()
        {
            SensorTypes = new Dictionary<string, SensorTypeInfo>
            {
                ["Temperature"] = new SensorTypeInfo { TypeId = 1, TypeName = "温度传感器", Unit = "°C" },
                ["Humidity"] = new SensorTypeInfo { TypeId = 2, TypeName = "湿度传感器", Unit = "%" },
                ["WindSpeed"] = new SensorTypeInfo { TypeId = 3, TypeName = "风速传感器", Unit = "m/s" },
                ["Pressure"] = new SensorTypeInfo { TypeId = 4, TypeName = "气压传感器", Unit = "hPa" },
                ["Vibration"] = new SensorTypeInfo { TypeId = 5, TypeName = "振动传感器", Unit = "m/s²" },
                ["Traffic"] = new SensorTypeInfo { TypeId = 6, TypeName = "交通传感器", Unit = "辆" }
            };
        }
    }

    #region 数据模型

    public class BridgeInfo
    {
        public int BridgeId { get; set; }
        public string BridgeName { get; set; }
        public string Location { get; set; }
    }

    public class BridgeDetails
    {
        public int BridgeId { get; set; }
        public string BridgeName { get; set; }
        public double Length { get; set; }
        public double Width { get; set; }
        public double NaturalFrequency { get; set; }
        public double DampingRatio { get; set; }
        public double ThermalExpansion { get; set; }
        public double RoughnessCoeff { get; set; }
    }

    public class SensorInfo
    {
        public int SensorId { get; set; }
        public string SensorCode { get; set; }
        public SensorTypeData SensorType { get; set; }  // 后端返回的是对象
        public string Location { get; set; }
        public decimal? MinRange { get; set; }
        public decimal? MaxRange { get; set; }
        public int? SampleRate { get; set; }
        public string Status { get; set; }
    }
    
    /// <summary>
    /// 传感器类型数据（与后端返回的JSON结构匹配）
    /// </summary>
    public class SensorTypeData
    {
        public int SensorTypeId { get; set; }
        public string TypeName { get; set; }
        public string Unit { get; set; }
        public string Description { get; set; }
    }

    public class SensorConfiguration
    {
        public string SensorId { get; set; }
        public string SensorType { get; set; }
        public string Location { get; set; }
        public decimal? MinRange { get; set; }
        public decimal? MaxRange { get; set; }
        public int? SampleRate { get; set; }
        public SensorState Status { get; set; }
        public int BackendSensorId { get; set; }
    }

    public class SensorTypeInfo
    {
        public int TypeId { get; set; }
        public string TypeName { get; set; }
        public string Unit { get; set; }
    }

    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }
    }

    public class CreateSensorRequest
    {
        public string SensorCode { get; set; }
        public int SensorTypeId { get; set; }
        public int BridgeId { get; set; }
        public string Location { get; set; }
        public decimal? MinRange { get; set; }
        public decimal? MaxRange { get; set; }
        public int? SampleRate { get; set; }
        public string Status { get; set; }
    }

    public class UpdateSensorRequest
    {
        public string Status { get; set; }
    }

    #endregion
}
