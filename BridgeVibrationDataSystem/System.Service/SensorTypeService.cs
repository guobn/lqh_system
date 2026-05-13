using System.Entity.Models;
using System.IRepository;
using System.IService;

namespace System.Service
{
    /// <summary>
    /// 传感器类型服务实现
    /// </summary>
    public class SensorTypeService : ISensorTypeService
    {
        private readonly IRepository<SensorType> _sensorTypeRepository;

        public SensorTypeService(IRepository<SensorType> sensorTypeRepository)
        {
            _sensorTypeRepository = sensorTypeRepository;
        }

        /// <summary>
        /// 获取所有传感器类型
        /// </summary>
        public async Task<IEnumerable<SensorType>> GetAllSensorTypesAsync()
        {
            return await _sensorTypeRepository.GetAllAsync();
        }

        /// <summary>
        /// 根据ID获取传感器类型
        /// </summary>
        public async Task<SensorType?> GetSensorTypeByIdAsync(int id)
        {
            return await _sensorTypeRepository.GetByIdAsync(id);
        }

        /// <summary>
        /// 创建传感器类型
        /// </summary>
        public async Task<SensorType> CreateSensorTypeAsync(SensorType sensorType)
        {
            if (string.IsNullOrWhiteSpace(sensorType.TypeName))
            {
                throw new ArgumentException("传感器类型名称不能为空");
            }

            // 检查类型名称是否已存在
            var existing = await _sensorTypeRepository.FirstOrDefaultAsync(t => t.TypeName == sensorType.TypeName);
            if (existing != null)
            {
                throw new InvalidOperationException($"传感器类型 '{sensorType.TypeName}' 已存在");
            }

            return await _sensorTypeRepository.AddAsync(sensorType);
        }

        /// <summary>
        /// 更新传感器类型
        /// </summary>
        public async Task<bool> UpdateSensorTypeAsync(SensorType sensorType)
        {
            var existing = await _sensorTypeRepository.GetByIdAsync(sensorType.SensorTypeId);
            if (existing == null)
            {
                return false;
            }

            existing.TypeName = sensorType.TypeName;
            existing.Unit = sensorType.Unit;
            existing.Description = sensorType.Description;

            await _sensorTypeRepository.UpdateAsync(existing);
            return true;
        }

        /// <summary>
        /// 删除传感器类型
        /// </summary>
        public async Task<bool> DeleteSensorTypeAsync(int id)
        {
            return await _sensorTypeRepository.DeleteByIdAsync(id);
        }
    }
}
