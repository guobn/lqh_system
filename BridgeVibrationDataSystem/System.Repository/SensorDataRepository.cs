using Microsoft.EntityFrameworkCore;
using System.Entity.Models;
using System.EntityFrameworkCore;
using System.IRepository;

namespace System.Repository
{
    /// <summary>
    /// 传感器数据仓储实现
    /// </summary>
    public class SensorDataRepository : Repository<SensorData>, ISensorDataRepository
    {
        public SensorDataRepository(BridgeDbContext context) : base(context)
        {
        }

        public async Task<SensorData?> GetLatestDataAsync(int sensorId)
        {
            return await _context.Set<SensorData>()
                .Where(sd => sd.SensorId == sensorId)
                .OrderByDescending(sd => sd.RecordTime)
                .FirstOrDefaultAsync();
        }

        public async Task<Dictionary<int, SensorData>> GetLatestDataMapAsync(IEnumerable<int> sensorIds)
        {
            var sensorIdList = sensorIds
                .Distinct()
                .ToList();

            if (sensorIdList.Count == 0)
            {
                return new Dictionary<int, SensorData>();
            }

            var latestData = await _context.Set<SensorData>()
                .Where(sd => sensorIdList.Contains(sd.SensorId))
                .GroupBy(sd => sd.SensorId)
                .Select(group => group
                    .OrderByDescending(item => item.RecordTime)
                    .ThenByDescending(item => item.DataId)
                    .First())
                .ToListAsync();

            return latestData.ToDictionary(item => item.SensorId, item => item);
        }

        public async Task<IEnumerable<SensorData>> GetDataByTimeRangeAsync(int sensorId, DateTime startTime, DateTime endTime)
        {
            return await _context.Set<SensorData>()
                .Where(sd => sd.SensorId == sensorId && sd.RecordTime >= startTime && sd.RecordTime <= endTime)
                .OrderBy(sd => sd.RecordTime)
                .ToListAsync();
        }

        public async Task BulkInsertAsync(IEnumerable<SensorData> dataList)
        {
            await _context.Set<SensorData>().AddRangeAsync(dataList);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<SensorData>> GetLatestNDataAsync(int sensorId, int count)
        {
            return await _context.Set<SensorData>()
                .Where(sd => sd.SensorId == sensorId)
                .OrderByDescending(sd => sd.RecordTime)
                .Take(count)
                .ToListAsync();
        }

        public async Task<IEnumerable<SensorData>> GetLatestDataByBridgeAsync(int bridgeId)
        {
            var sensorIds = await _context.Set<Sensor>()
                .Where(s => s.BridgeId == bridgeId)
                .Select(s => s.SensorId)
                .ToListAsync();

            var latestData = new List<SensorData>();
            foreach (var sensorId in sensorIds)
            {
                var data = await GetLatestDataAsync(sensorId);
                if (data != null)
                    latestData.Add(data);
            }

            return latestData;
        }

        public async Task<int> DeleteDataBeforeAsync(DateTime date)
        {
            var oldData = await _context.Set<SensorData>()
                .Where(sd => sd.RecordTime < date)
                .ToListAsync();

            _context.Set<SensorData>().RemoveRange(oldData);
            await _context.SaveChangesAsync();

            return oldData.Count;
        }
    }
}
