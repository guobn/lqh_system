using System;

namespace BridgeVibrateDataSystem.Models.Sensor
{
    /// <summary>
    /// 传感器数据基类
    /// </summary>
    public abstract class SensorData
    {
        /// <summary>
        /// 传感器ID
        /// </summary>
        public string SensorId { get; set; }
        
        /// <summary>
        /// 传感器类型
        /// </summary>
        public string SensorType { get; set; }
        
        /// <summary>
        /// 数据采集时间
        /// </summary>
        public DateTime Timestamp { get; set; }
        
        /// <summary>
        /// 传感器状态
        /// </summary>
        public string SensorStatus { get; set; } = "NORMAL";
    }
    
    /// <summary>
    /// 温度传感器数据
    /// </summary>
    public class TemperatureSensorData : SensorData
    {
        /// <summary>
        /// 温度值（摄氏度）
        /// </summary>
        public double Temperature { get; set; }
    }
    
    /// <summary>
    /// 湿度传感器数据
    /// </summary>
    public class HumiditySensorData : SensorData
    {
        /// <summary>
        /// 湿度值（百分比）
        /// </summary>
        public double Humidity { get; set; }
    }
    
    /// <summary>
    /// 风速传感器数据
    /// </summary>
    public class WindSpeedSensorData : SensorData
    {
        /// <summary>
        /// 风速值（米/秒）
        /// </summary>
        public double WindSpeed { get; set; }
        
        /// <summary>
        /// 风向（度）
        /// </summary>
        public double WindDirection { get; set; }
    }
    
    /// <summary>
    /// 气压传感器数据
    /// </summary>
    public class PressureSensorData : SensorData
    {
        /// <summary>
        /// 气压值（百帕）
        /// </summary>
        public double Pressure { get; set; }
    }
    
    /// <summary>
    /// 振动传感器数据
    /// </summary>
    public class VibrationSensorData : SensorData
    {
        /// <summary>
        /// X轴加速度（米/秒²）
        /// </summary>
        public double AccelerationX { get; set; }
        
        /// <summary>
        /// Y轴加速度（米/秒²）
        /// </summary>
        public double AccelerationY { get; set; }
        
        /// <summary>
        /// Z轴加速度（米/秒²）
        /// </summary>
        public double AccelerationZ { get; set; }
        
        /// <summary>
        /// 频率（赫兹）
        /// </summary>
        public double Frequency { get; set; }
        
        /// <summary>
        /// 位移（毫米）
        /// </summary>
        public double Displacement { get; set; }
        
        /// <summary>
        /// 应变（微应变）
        /// </summary>
        public double Strain { get; set; }
    }
    
    /// <summary>
    /// 交通传感器数据
    /// </summary>
    public class TrafficSensorData : SensorData
    {
        /// <summary>
        /// 车辆数量
        /// </summary>
        public int VehicleCount { get; set; }
        
        /// <summary>
        /// 平均车速（公里/小时）
        /// </summary>
        public double AverageSpeed { get; set; }
        
        /// <summary>
        /// 交通强度
        /// </summary>
        public double TrafficIntensity { get; set; }
    }
    
    /// <summary>
    /// 位移传感器数据
    /// </summary>
    public class DisplacementSensorData : SensorData
    {
        /// <summary>
        /// 位移值（毫米）
        /// </summary>
        public double Displacement { get; set; }
    }
    
    /// <summary>
    /// 应变传感器数据
    /// </summary>
    public class StrainSensorData : SensorData
    {
        /// <summary>
        /// 应变值（微应变）
        /// </summary>
        public double Strain { get; set; }
    }
    
    /// <summary>
    /// 降雨量传感器数据
    /// </summary>
    public class RainfallSensorData : SensorData
    {
        /// <summary>
        /// 降雨量（毫米/小时）
        /// </summary>
        public double Rainfall { get; set; }
    }
}
