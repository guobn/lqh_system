﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿using BridgeVibrateDataSystem.Models.Sensor;
using BridgeVibrateDataSystem.Models.Simulation;

namespace BridgeVibrateDataSystem.Services
{
    /// <summary>
    /// 传感器模拟器服务接口
    /// </summary>
    public interface ISensorSimulator
    {
        void Start();
        void Stop();
        VibrationData GenerateData();
        List<object> GenerateAllSensorData();
        void UpdateBridgeParameters(BridgeParameters parameters);
        void UpdateEnvironmentParameters(EnvironmentParameters parameters);
        void UpdateSceneMode(SceneMode mode);
        void UpdateVehicleParameters(VehicleParameters parameters);
        void SetStructuralDamage(double damage);
        void TriggerAnomaly(AnomalyType anomaly);
        string ProcessSensorCommand(SensorCommand command);
        List<SensorStatusInfo> GetAllSensorStatuses();
        SensorStatusInfo GetSensorStatus(string sensorId);
        SimulationStatus GetStatus();
        SimulationParameters GetParameters();
    }

    public enum SceneMode
    {
        NormalTraffic,   // 正常交通
        PeakHours,       // 高峰时段
        LateNight,       // 深夜低流量
        StrongWind,      // 强风天气
        HighTemperature, // 高温天气
        Rainy,           // 降雨天气
        Earthquake,      // 地震模拟
        Overload,        // 超载模拟
        VehicleAccident, // 车辆事故
        Custom           // 自定义模式
    }

    public enum AnomalyType
    {
        SensorFault,
        OverloadWarning,
        ResonanceWarning,
        StructuralDamage,
        ClearAll
    }

    public class EnvironmentParameters
    {
        public double Temperature { get; set; } = 20;
        public double Humidity { get; set; } = 60;
        public double WindSpeed { get; set; } = 5;
        public double WindDirection { get; set; } = 0; // 风向：0-360度
        public double Pressure { get; set; } = 1013;
        public bool IsRaining { get; set; } = false;
        public double RainIntensity { get; set; } = 0;
    }

    public class VehicleParameters
    {
        public double TrafficIntensity { get; set; } = 1.0;
        public double HeavyTruckRatio { get; set; } = 0.15;
        public double TruckRatio { get; set; } = 0.25;
        public double CarRatio { get; set; } = 0.60;
        public double AverageSpeed { get; set; } = 60;
    }

    public class SimulationStatus
    {
        public bool IsRunning { get; set; }
        public SceneMode CurrentMode { get; set; }
        public DateTime StartTime { get; set; }
        public long DataGeneratedCount { get; set; }
        public double CurrentStructuralDamage { get; set; }
        public int CurrentVehicleCount { get; set; }
        public string LastAnomaly { get; set; }
        public int CurrentBridgeId { get; set; }
        public int TotalSensorCount { get; set; }
        public int OnlineSensorCount { get; set; }
        public int OfflineSensorCount { get; set; }
        public int FaultSensorCount { get; set; }
        public int ClosedSensorCount { get; set; }
        public bool IsWebSocketConnected { get; set; }
    }

    public class SimulationParameters
    {
        public BridgeParameters Bridge { get; set; }
        public EnvironmentParameters Environment { get; set; }
        public VehicleParameters Vehicle { get; set; }
        public SceneMode Mode { get; set; }
    }
}
