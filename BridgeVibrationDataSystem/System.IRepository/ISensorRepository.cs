using System.Entity.Models;

namespace System.IRepository
{
    /// <summary>
    /// 传感器仓储接口
    /// </summary>
    public interface ISensorRepository : IRepository<Sensor>
    {
        /// <summary>
        /// 获取指定桥梁的所有传感器
        /// </summary>
        Task<IEnumerable<Sensor>> GetSensorsByBridgeIdAsync(int bridgeId);

        /// <summary>
        /// 获取传感器及其类型信息
        /// </summary>
        Task<Sensor?> GetSensorWithTypeAsync(int sensorId);

        /// <summary>
        /// 根据传感器编码获取
        /// </summary>
        Task<Sensor?> GetBySensorCodeAsync(string sensorCode);

        /// <summary>
        /// 根据一组传感器编码批量获取
        /// </summary>
        Task<IEnumerable<Sensor>> GetBySensorCodesAsync(IEnumerable<string> sensorCodes);

        /// <summary>
        /// 获取指定状态的传感器
        /// </summary>
        Task<IEnumerable<Sensor>> GetSensorsByStatusAsync(string status);

        /// <summary>
        /// 获取指定类型的传感器
        /// </summary>
        Task<IEnumerable<Sensor>> GetSensorsByTypeAsync(int sensorTypeId);

        /// <summary>
        /// 更新传感器状态
        /// </summary>
        Task<bool> UpdateStatusAsync(int sensorId, string status);
    }
}
