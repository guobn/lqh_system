using Microsoft.EntityFrameworkCore;
using System.Entity.Models;
using System.EntityFrameworkCore;
using System.IRepository;

namespace System.Repository
{
    /// <summary>
    /// 报警记录仓储实现
    /// </summary>
    public class AlarmRecordRepository : Repository<AlarmRecord>, IAlarmRecordRepository
    {
        public AlarmRecordRepository(BridgeDbContext context) : base(context)
        {
        }

        public override async Task<IEnumerable<AlarmRecord>> GetAllAsync()
        {
            return await _context.Set<AlarmRecord>()
                .Include(a => a.Bridge)
                .Include(a => a.Sensor)
                    .ThenInclude(s => s.SensorType)
                .OrderByDescending(a => a.AlarmTime)
                .ToListAsync();
        }

        public override async Task<AlarmRecord?> GetByIdAsync(int id)
        {
            return await _context.Set<AlarmRecord>()
                .Include(a => a.Bridge)
                .Include(a => a.Sensor)
                    .ThenInclude(s => s.SensorType)
                .FirstOrDefaultAsync(a => a.AlarmId == id);
        }

        public async Task<IEnumerable<AlarmRecord>> GetAlarmsByBridgeIdAsync(int bridgeId)
        {
            return await _context.Set<AlarmRecord>()
                .Include(a => a.Bridge)
                .Include(a => a.Sensor)
                    .ThenInclude(s => s.SensorType)
                .Where(a => a.BridgeId == bridgeId)
                .OrderByDescending(a => a.AlarmTime)
                .ToListAsync();
        }

        public async Task<IEnumerable<AlarmRecord>> GetAlarmsBySensorIdAsync(int sensorId)
        {
            return await _context.Set<AlarmRecord>()
                .Where(a => a.SensorId == sensorId)
                .OrderByDescending(a => a.AlarmTime)
                .ToListAsync();
        }

        public async Task<IEnumerable<AlarmRecord>> GetAlarmsByStatusAsync(bool isAcknowledged)
        {
            return await _context.Set<AlarmRecord>()
                .Include(a => a.Bridge)
                .Include(a => a.Sensor)
                    .ThenInclude(s => s.SensorType)
                .Where(a => a.IsAcknowledged == isAcknowledged)
                .OrderByDescending(a => a.AlarmTime)
                .ToListAsync();
        }

        public async Task<IEnumerable<AlarmRecord>> GetAlarmsByTimeRangeAsync(DateTime startTime, DateTime endTime)
        {
            return await _context.Set<AlarmRecord>()
                .Include(a => a.Bridge)
                .Include(a => a.Sensor)
                    .ThenInclude(s => s.SensorType)
                .Where(a => a.AlarmTime >= startTime && a.AlarmTime <= endTime)
                .OrderByDescending(a => a.AlarmTime)
                .ToListAsync();
        }

        public async Task<bool> AcknowledgeAlarmAsync(int alarmId, int acknowledgedBy)
        {
            var alarm = await GetByIdAsync(alarmId);
            if (alarm == null) return false;

            alarm.IsAcknowledged = true;
            alarm.AcknowledgedBy = acknowledgedBy;
            alarm.AcknowledgedTime = DateTime.Now;

            await UpdateAsync(alarm);
            return true;
        }

        public async Task<bool> ResolveAlarmAsync(int alarmId, string resolution)
        {
            var alarm = await GetByIdAsync(alarmId);
            if (alarm == null) return false;

            alarm.Resolved = true;
            alarm.Resolution = resolution;

            await UpdateAsync(alarm);
            return true;
        }

        public async Task<int> GetUnacknowledgedCountAsync()
        {
            return await _context.Set<AlarmRecord>()
                .CountAsync(a => !a.IsAcknowledged);
        }

        public async Task<IEnumerable<AlarmRecord>> GetLatestAlarmsAsync(int count)
        {
            return await _context.Set<AlarmRecord>()
                .Include(a => a.Bridge)
                .Include(a => a.Sensor)
                    .ThenInclude(s => s.SensorType)
                .OrderByDescending(a => a.AlarmTime)
                .Take(count)
                .ToListAsync();
        }
    }
}
