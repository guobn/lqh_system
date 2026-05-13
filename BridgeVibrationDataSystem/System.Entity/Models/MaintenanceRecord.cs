namespace System.Entity.Models
{
    /// <summary>
    /// 维修记录表 - 存储桥梁的实际维修历史记录
    /// </summary>
    public class MaintenanceRecord
    {
        /// <summary>
        /// 记录ID - 主键，自增
        /// </summary>
        public int RecordId { get; set; }

        /// <summary>
        /// 桥梁ID - 外键关联桥梁表
        /// </summary>
        public int BridgeId { get; set; }

        /// <summary>
        /// 关联任务ID - 外键关联养护任务表，可为空
        /// </summary>
        public int? TaskId { get; set; }

        /// <summary>
        /// 维修日期 - 实际进行维修的日期
        /// </summary>
        public DateTime MaintenanceDate { get; set; }

        /// <summary>
        /// 维修类型 - 日常养护/紧急维修/定期检查
        /// </summary>
        public string MaintenanceType { get; set; } = string.Empty;

        /// <summary>
        /// 维修描述 - 详细的维修内容说明
        /// </summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// 执行人 - 实际执行维修的人员姓名（可能为外部人员）
        /// </summary>
        public string? PerformedBy { get; set; }

        /// <summary>
        /// 维修费用 - 单位：元
        /// </summary>
        public decimal? Cost { get; set; }

        /// <summary>
        /// 附件 - 附件路径或描述
        /// </summary>
        public string? Attachments { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// 关联的桥梁实体
        /// </summary>
        public Bridge Bridge { get; set; } = null!;

        /// <summary>
        /// 关联的养护任务实体
        /// </summary>
        public MaintenanceTask? MaintenanceTask { get; set; }
    }
}
