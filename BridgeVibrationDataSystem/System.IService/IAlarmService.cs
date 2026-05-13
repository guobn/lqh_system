using System.Entity.Models;

namespace System.IService
{
    /// <summary>
    /// 报警服务接口
    /// </summary>
    public interface IAlarmService
    {
        /// <summary>
        /// 获取所有报警
        /// </summary>
        Task<IEnumerable<AlarmRecord>> GetAllAlarmsAsync();

        /// <summary>
        /// 根据ID获取报警
        /// </summary>
        Task<AlarmRecord?> GetAlarmByIdAsync(int id);

        /// <summary>
        /// 获取指定桥梁的报警
        /// </summary>
        Task<IEnumerable<AlarmRecord>> GetAlarmsByBridgeIdAsync(int bridgeId);

        /// <summary>
        /// 获取指定传感器的报警
        /// </summary>
        Task<IEnumerable<AlarmRecord>> GetAlarmsBySensorIdAsync(int sensorId);

        /// <summary>
        /// 创建报警
        /// </summary>
        Task<AlarmRecord> CreateAlarmAsync(AlarmRecord alarm);

        /// <summary>
        /// 确认报警
        /// </summary>
        Task<bool> AcknowledgeAlarmAsync(int alarmId, int acknowledgedBy);

        /// <summary>
        /// 批量确认报警
        /// </summary>
        Task<bool> BatchAcknowledgeAlarmsAsync(IEnumerable<int> alarmIds, int acknowledgedBy);

        /// <summary>
        /// 解决报警
        /// </summary>
        Task<bool> ResolveAlarmAsync(int alarmId, string resolution);

        /// <summary>
        /// 删除报警
        /// </summary>
        Task<bool> DeleteAlarmAsync(int id);

        /// <summary>
        /// 获取报警统计
        /// </summary>
        Task<AlarmStatistics> GetAlarmStatisticsAsync();

        /// <summary>
        /// 获取最新的N条报警
        /// </summary>
        Task<IEnumerable<AlarmRecord>> GetLatestAlarmsAsync(int count);

        /// <summary>
        /// 检查并生成报警（根据传感器数据）
        /// </summary>
        Task<List<AlarmRecord>> CheckAndGenerateAlarmsAsync(SensorData sensorData, Sensor sensor, Bridge bridge);
    }

    /// <summary>
    /// 报警统计
    /// </summary>
    public class AlarmStatistics
    {
        public int Total { get; set; }
        public int Unacknowledged { get; set; }
        public int Acknowledged { get; set; }
        public int Resolved { get; set; }
        public int Today { get; set; }
        public int RedLevel { get; set; }
        public int OrangeLevel { get; set; }
        public int YellowLevel { get; set; }
    }
}
