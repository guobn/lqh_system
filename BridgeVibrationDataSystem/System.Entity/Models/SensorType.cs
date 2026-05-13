namespace System.Entity.Models
{
    /// <summary>
    /// 传感器类型表 - 存储各类传感器的定义信息
    /// </summary>
    public class SensorType
    {
        /// <summary>
        /// 传感器类型ID - 主键，自增
        /// </summary>
        public int SensorTypeId { get; set; }

        /// <summary>
        /// 类型名称 - 如：Temperature、Humidity、Vibration等
        /// </summary>
        public string TypeName { get; set; } = string.Empty;

        /// <summary>
        /// 计量单位 - 如：°C、%RH、m/s等
        /// </summary>
        public string? Unit { get; set; }

        /// <summary>
        /// 类型描述 - 说明该传感器类型的用途
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// 传感器列表 - 该类型的所有传感器实例
        /// </summary>
        public ICollection<Sensor> Sensors { get; set; } = new List<Sensor>();
    }
}
