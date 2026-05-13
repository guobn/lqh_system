using System;

namespace BridgeVibrateDataSystem.Models.Sensor
{
    /// <summary>
    /// 传感器状态信息
    /// </summary>
    public class SensorStatusInfo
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
        /// 传感器状态
        /// </summary>
        public SensorState State { get; set; }
        
        /// <summary>
        /// 最后更新时间
        /// </summary>
        public DateTime LastUpdated { get; set; }
        
        /// <summary>
        /// 错误信息
        /// </summary>
        public string ErrorMessage { get; set; }
    }
    
    /// <summary>
    /// 传感器状态枚举
    /// </summary>
    public enum SensorState
    {
        /// <summary>
        /// 离线
        /// </summary>
        Offline,
        /// <summary>
        /// 在线
        /// </summary>
        Online,
        /// <summary>
        /// 故障
        /// </summary>
        Fault,
        /// <summary>
        /// 关闭
        /// </summary>
        Closed
    }
    
    /// <summary>
    /// 传感器命令
    /// </summary>
    public class SensorCommand
    {
        /// <summary>
        /// 传感器ID
        /// </summary>
        public string SensorId { get; set; }
        
        /// <summary>
        /// 命令类型
        /// </summary>
        public string Command { get; set; }
        
        /// <summary>
        /// 命令参数
        /// </summary>
        public object Parameters { get; set; }
    }
}
