using System.Entity.Models;

namespace System.IRepository
{
    /// <summary>
    /// 报警记录仓储接口
    /// </summary>
    public interface IAlarmRecordRepository : IRepository<AlarmRecord>
    {
        /// <summary>
        /// 获取指定桥梁的报警记录
        /// </summary>
        Task<IEnumerable<AlarmRecord>> GetAlarmsByBridgeIdAsync(int bridgeId);

        /// <summary>
        /// 获取指定传感器的报警记录
        /// </summary>
        Task<IEnumerable<AlarmRecord>> GetAlarmsBySensorIdAsync(int sensorId);

        /// <summary>
        /// 获取指定状态的报警记录
        /// </summary>
        Task<IEnumerable<AlarmRecord>> GetAlarmsByStatusAsync(bool isAcknowledged);

        /// <summary>
        /// 获取时间范围内的报警记录
        /// </summary>
        Task<IEnumerable<AlarmRecord>> GetAlarmsByTimeRangeAsync(DateTime startTime, DateTime endTime);

        /// <summary>
        /// 确认报警
        /// </summary>
        Task<bool> AcknowledgeAlarmAsync(int alarmId, int acknowledgedBy);

        /// <summary>
        /// 解决报警
        /// </summary>
        Task<bool> ResolveAlarmAsync(int alarmId, string resolution);

        /// <summary>
        /// 获取未确认的报警数量
        /// </summary>
        Task<int> GetUnacknowledgedCountAsync();

        /// <summary>
        /// 获取最新的N条报警
        /// </summary>
        Task<IEnumerable<AlarmRecord>> GetLatestAlarmsAsync(int count);
    }
}
