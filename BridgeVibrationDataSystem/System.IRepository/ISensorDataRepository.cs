using System.Entity.Models;

namespace System.IRepository
{
    /// <summary>
    /// 传感器数据仓储接口
    /// </summary>
    public interface ISensorDataRepository : IRepository<SensorData>
    {
        /// <summary>
        /// 获取指定传感器的最新数据
        /// </summary>
        Task<SensorData?> GetLatestDataAsync(int sensorId);

        /// <summary>
        /// 批量获取多个传感器的最新数据
        /// </summary>
        Task<Dictionary<int, SensorData>> GetLatestDataMapAsync(IEnumerable<int> sensorIds);

        /// <summary>
        /// 获取指定传感器的时间范围数据
        /// </summary>
        Task<IEnumerable<SensorData>> GetDataByTimeRangeAsync(int sensorId, DateTime startTime, DateTime endTime);

        /// <summary>
        /// 批量插入传感器数据
        /// </summary>
        Task BulkInsertAsync(IEnumerable<SensorData> dataList);

        /// <summary>
        /// 获取指定传感器的最新N条数据
        /// </summary>
        Task<IEnumerable<SensorData>> GetLatestNDataAsync(int sensorId, int count);

        /// <summary>
        /// 获取指定桥梁的所有传感器最新数据
        /// </summary>
        Task<IEnumerable<SensorData>> GetLatestDataByBridgeAsync(int bridgeId);

        /// <summary>
        /// 删除指定时间之前的历史数据
        /// </summary>
        Task<int> DeleteDataBeforeAsync(DateTime date);
    }
}
