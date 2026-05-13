namespace System.Entity.Models
{
    /// <summary>
    /// 报警记录表 - 存储桥梁监测报警信息
    /// </summary>
    public class AlarmRecord
    {
        /// <summary>
        /// 报警ID - 主键，自增
        /// </summary>
        public int AlarmId { get; set; }

        /// <summary>
        /// 桥梁ID - 外键关联桥梁表
        /// </summary>
        public int BridgeId { get; set; }

        /// <summary>
        /// 传感器ID - 外键关联传感器表，可为空（整体报警时）
        /// </summary>
        public int? SensorId { get; set; }

        /// <summary>
        /// 报警时间 - 报警触发时间
        /// </summary>
        public DateTime AlarmTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 报警等级 - 红色/橙色/黄色
        /// </summary>
        public string AlarmLevel { get; set; } = string.Empty;

        /// <summary>
        /// 报警类型 - 如：位移超限、应变超限、频率异常等
        /// </summary>
        public string AlarmType { get; set; } = string.Empty;

        /// <summary>
        /// 报警消息 - 详细的报警描述
        /// </summary>
        public string? Message { get; set; }

        /// <summary>
        /// 触发值 - 导致报警的监测数值
        /// </summary>
        public decimal? Value { get; set; }

        /// <summary>
        /// 阈值 - 触发报警的阈值
        /// </summary>
        public decimal? Threshold { get; set; }

        /// <summary>
        /// 是否已确认 - 标记报警是否已被处理人员查看
        /// </summary>
        public bool IsAcknowledged { get; set; } = false;

        /// <summary>
        /// 确认人ID - 外键关联用户表
        /// </summary>
        public int? AcknowledgedBy { get; set; }

        /// <summary>
        /// 确认时间
        /// </summary>
        public DateTime? AcknowledgedTime { get; set; }

        /// <summary>
        /// 是否已解决 - 标记报警问题是否已处理完毕
        /// </summary>
        public bool Resolved { get; set; } = false;

        /// <summary>
        /// 解决方案 - 处理该报警的措施说明
        /// </summary>
        public string? Resolution { get; set; }

        /// <summary>
        /// 关联的桥梁实体
        /// </summary>
        public Bridge Bridge { get; set; } = null!;

        /// <summary>
        /// 关联的传感器实体
        /// </summary>
        public Sensor? Sensor { get; set; }

        /// <summary>
        /// 关联的确认人实体
        /// </summary>
        public User? AcknowledgedUser { get; set; }
    }
}
