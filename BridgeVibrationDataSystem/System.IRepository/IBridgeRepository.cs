using System.Entity.Models;

namespace System.IRepository
{
    /// <summary>
    /// 桥梁仓储接口
    /// </summary>
    public interface IBridgeRepository : IRepository<Bridge>
    {
        /// <summary>
        /// 获取桥梁及其传感器
        /// </summary>
        Task<Bridge?> GetBridgeWithSensorsAsync(int bridgeId);

        /// <summary>
        /// 获取桥梁列表及其传感器数量
        /// </summary>
        Task<IEnumerable<Bridge>> GetBridgesWithSensorCountAsync();

        /// <summary>
        /// 根据名称搜索桥梁
        /// </summary>
        Task<IEnumerable<Bridge>> SearchByNameAsync(string name);
    }
}
