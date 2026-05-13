namespace BridgeVibrationDataSystem.Models.BridgeHealth
{
    /// <summary>
    /// 桥梁健康状态枚举
    /// </summary>
    public enum BridgeHealthStatus
    {
        /// <summary>
        /// 健康 - 正常状态
        /// </summary>
        Healthy = 0,

        /// <summary>
        /// 亚健康 - 轻微异常，需要关注
        /// </summary>
        SubHealthy = 1,

        /// <summary>
        /// 轻度损伤 - 需要检查维护
        /// </summary>
        LightDamage = 2,

        /// <summary>
        /// 中度损伤 - 需要立即处理
        /// </summary>
        ModerateDamage = 3,

        /// <summary>
        /// 严重损伤 - 危险状态，需紧急处理
        /// </summary>
        SevereDamage = 4
    }

    /// <summary>
    /// 预警等级枚举
    /// </summary>
    public enum AlertLevel
    {
        /// <summary>
        /// 正常
        /// </summary>
        Normal = 0,

        /// <summary>
        /// 蓝色预警 - 注意
        /// </summary>
        Blue = 1,

        /// <summary>
        /// 黄色预警 - 警告
        /// </summary>
        Yellow = 2,

        /// <summary>
        /// 橙色预警 - 严重
        /// </summary>
        Orange = 3,

        /// <summary>
        /// 红色预警 - 危险
        /// </summary>
        Red = 4
    }

    /// <summary>
    /// 传感器类型枚举
    /// </summary>
    public enum SensorCategory
    {
        /// <summary>
        /// 振动传感器
        /// </summary>
        Vibration = 0,

        /// <summary>
        /// 应变传感器
        /// </summary>
        Strain = 1,

        /// <summary>
        /// 位移传感器
        /// </summary>
        Displacement = 2,

        /// <summary>
        /// 温度传感器
        /// </summary>
        Temperature = 3,

        /// <summary>
        /// 湿度传感器
        /// </summary>
        Humidity = 4,

        /// <summary>
        /// 风速传感器
        /// </summary>
        WindSpeed = 5,

        /// <summary>
        /// 压力传感器
        /// </summary>
        Pressure = 6,

        /// <summary>
        /// 交通传感器
        /// </summary>
        Traffic = 7
    }
}
