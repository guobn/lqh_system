namespace System.Entity.Models
{
    /// <summary>
    /// 养护任务表 - 存储桥梁的养护维修任务信息
    /// </summary>
    public class MaintenanceTask
    {
        /// <summary>
        /// 任务ID - 主键，自增
        /// </summary>
        public int TaskId { get; set; }

        /// <summary>
        /// 桥梁ID - 外键关联桥梁表
        /// </summary>
        public int BridgeId { get; set; }

        /// <summary>
        /// 任务标题 - 养护任务的简要说明
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// 任务描述 - 详细的养护内容说明
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// 优先级 - 高/中/低
        /// </summary>
        public string Priority { get; set; } = string.Empty;

        /// <summary>
        /// 任务状态 - 待处理/进行中/已完成/已取消
        /// </summary>
        public string Status { get; set; } = string.Empty;

        /// <summary>
        /// 负责人ID - 外键关联用户表
        /// </summary>
        public int? AssignedTo { get; set; }

        /// <summary>
        /// 创建人ID - 外键关联用户表
        /// </summary>
        public int? CreatedBy { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// 截止日期
        /// </summary>
        public DateTime? DueDate { get; set; }

        /// <summary>
        /// 完成时间
        /// </summary>
        public DateTime? CompletedAt { get; set; }

        /// <summary>
        /// 完成备注 - 任务完成时的说明
        /// </summary>
        public string? CompletionNotes { get; set; }

        /// <summary>
        /// 关联的桥梁实体
        /// </summary>
        public Bridge Bridge { get; set; } = null!;

        /// <summary>
        /// 关联的负责人实体
        /// </summary>
        public User? AssignedUser { get; set; }

        /// <summary>
        /// 关联的创建人实体
        /// </summary>
        public User? Creator { get; set; }

        /// <summary>
        /// 维修记录列表 - 该任务关联的维修记录
        /// </summary>
        public ICollection<MaintenanceRecord> MaintenanceRecords { get; set; } = new List<MaintenanceRecord>();
    }
}
