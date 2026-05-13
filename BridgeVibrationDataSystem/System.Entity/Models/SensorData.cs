namespace System.Entity.Models
{
    /// <summary>
    /// 传感器数据表 - 存储所有传感器采集的监测数据（通用宽表设计）
    /// </summary>
    public class SensorData
    {
        /// <summary>
        /// 数据ID - 主键，自增，bigint类型支持大量数据
        /// </summary>
        public long DataId { get; set; }

        /// <summary>
        /// 传感器ID - 外键关联传感器表
        /// </summary>
        public int SensorId { get; set; }

        /// <summary>
        /// 记录时间 - 数据采集的时间戳
        /// </summary>
        public DateTime RecordTime { get; set; }

        // ========== 通用数值字段（根据传感器类型存储不同数据） ==========

        /// <summary>
        /// 通用数值1 - 温度、湿度、风速、气压、车流量、平均速度、加速度X等
        /// </summary>
        public decimal? ValueFloat1 { get; set; }

        /// <summary>
        /// 通用数值2 - 风向、加速度Y等
        /// </summary>
        public decimal? ValueFloat2 { get; set; }

        /// <summary>
        /// 通用数值3 - 加速度Z等
        /// </summary>
        public decimal? ValueFloat3 { get; set; }

        /// <summary>
        /// 通用数值4 - 振动频率等
        /// </summary>
        public decimal? ValueFloat4 { get; set; }

        /// <summary>
        /// 通用数值5 - 位移等
        /// </summary>
        public decimal? ValueFloat5 { get; set; }

        /// <summary>
        /// 通用数值6 - 应变等
        /// </summary>
        public decimal? ValueFloat6 { get; set; }

        /// <summary>
        /// 通用整型值 - 交通强度等
        /// </summary>
        public int? ValueInt1 { get; set; }

        /// <summary>
        /// 传感器状态标识 - 如：NORMAL、WARNING、ERROR等
        /// </summary>
        public string? Status { get; set; }

        /// <summary>
        /// 关联的传感器实体
        /// </summary>
        public Sensor Sensor { get; set; } = null!;
    }
}
