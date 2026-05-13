namespace Cms.WebApi.Models
{
    /// <summary>
    /// 传感器状态枚举
    /// </summary>
    public enum SensorStatus
    {
        /// <summary>
        /// 正常
        /// </summary>
        NORMAL = 0,

        /// <summary>
        /// 警告
        /// </summary>
        WARNING = 1,

        /// <summary>
        /// 故障
        /// </summary>
        ERROR = 2,

        /// <summary>
        /// 离线
        /// </summary>
        OFFLINE = 3,
        /// <summary>
        /// 异常
        /// </summary>
        CRITICAL=4
    }
}
