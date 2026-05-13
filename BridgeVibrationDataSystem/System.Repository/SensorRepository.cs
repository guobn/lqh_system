using Microsoft.EntityFrameworkCore;
using System.Entity.Models;
using System.EntityFrameworkCore;
using System.IRepository;

namespace System.Repository
{
    /// <summary>
    /// 传感器仓储实现
    /// </summary>
    public class SensorRepository : Repository<Sensor>, ISensorRepository
    {
        public SensorRepository(BridgeDbContext context) : base(context)
        {
        }

        /// <summary>
        /// 获取所有传感器（包含SensorType）
        /// </summary>
        public override async Task<IEnumerable<Sensor>> GetAllAsync()
        {
            return await _context.Set<Sensor>()
                .Include(s => s.SensorType)
                .Include(s => s.Bridge)
                .ToListAsync();
        }

        public async Task<IEnumerable<Sensor>> GetSensorsByBridgeIdAsync(int bridgeId)
        {
            return await _context.Set<Sensor>()
                .Include(s => s.SensorType)
                .Where(s => s.BridgeId == bridgeId)
                .ToListAsync();
        }

        public async Task<Sensor?> GetSensorWithTypeAsync(int sensorId)
        {
            return await _context.Set<Sensor>()
                .Include(s => s.SensorType)
                .Include(s => s.Bridge)
                .FirstOrDefaultAsync(s => s.SensorId == sensorId);
        }

        public async Task<Sensor?> GetBySensorCodeAsync(string sensorCode)
        {
            return await _context.Set<Sensor>()
                .Include(s => s.SensorType)
                .Include(s => s.Bridge)
                .FirstOrDefaultAsync(s => s.SensorCode == sensorCode);
        }

        public async Task<IEnumerable<Sensor>> GetBySensorCodesAsync(IEnumerable<string> sensorCodes)
        {
            var codeList = sensorCodes
                .Where(code => !string.IsNullOrWhiteSpace(code))
                .Distinct()
                .ToList();

            if (codeList.Count == 0)
            {
                return Enumerable.Empty<Sensor>();
            }

            return await _context.Set<Sensor>()
                .Include(s => s.SensorType)
                .Include(s => s.Bridge)
                .Where(s => codeList.Contains(s.SensorCode))
                .ToListAsync();
        }

        public async Task<IEnumerable<Sensor>> GetSensorsByStatusAsync(string status)
        {
            return await _context.Set<Sensor>()
                .Include(s => s.SensorType)
                .Where(s => s.Status == status)
                .ToListAsync();
        }

        public async Task<IEnumerable<Sensor>> GetSensorsByTypeAsync(int sensorTypeId)
        {
            return await _context.Set<Sensor>()
                .Include(s => s.SensorType)
                .Where(s => s.SensorTypeId == sensorTypeId)
                .ToListAsync();
        }

        public async Task<bool> UpdateStatusAsync(int sensorId, string status)
        {
            var sensor = await GetByIdAsync(sensorId);
            if (sensor == null) return false;

            sensor.Status = status;
            await UpdateAsync(sensor);
            return true;
        }
    }
}
