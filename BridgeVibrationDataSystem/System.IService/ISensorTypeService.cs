using System.Entity.Models;

namespace System.IService
{
    /// <summary>
    /// 传感器类型服务接口
    /// </summary>
    public interface ISensorTypeService
    {
        /// <summary>
        /// 获取所有传感器类型
        /// </summary>
        Task<IEnumerable<SensorType>> GetAllSensorTypesAsync();

        /// <summary>
        /// 根据ID获取传感器类型
        /// </summary>
        Task<SensorType?> GetSensorTypeByIdAsync(int id);

        /// <summary>
        /// 创建传感器类型
        /// </summary>
        Task<SensorType> CreateSensorTypeAsync(SensorType sensorType);

        /// <summary>
        /// 更新传感器类型
        /// </summary>
        Task<bool> UpdateSensorTypeAsync(SensorType sensorType);

        /// <summary>
        /// 删除传感器类型
        /// </summary>
        Task<bool> DeleteSensorTypeAsync(int id);
    }
}
