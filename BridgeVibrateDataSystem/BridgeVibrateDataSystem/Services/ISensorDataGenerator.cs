using BridgeVibrateDataSystem.Models.Simulation;

namespace BridgeVibrateDataSystem.Services
{
    /// <summary>
    /// 传感器数据生成器接口
    /// </summary>
    public interface ISensorDataGenerator
    {
        /// <summary>
        /// 生成传感器数据
        /// </summary>
        object GenerateData();
        
        /// <summary>
        /// 获取传感器类型
        /// </summary>
        string SensorType { get; }
        
        /// <summary>
        /// 获取传感器ID
        /// </summary>
        string SensorId { get; }
        
        /// <summary>
        /// 获取传感器ID（整数）
        /// </summary>
        int SensorIdInt { get; }
        
        /// <summary>
        /// 更新环境参数引用
        /// </summary>
        void UpdateEnvironmentParameters(EnvironmentParameters parameters);
    }
}
