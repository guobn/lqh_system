namespace System.Entity.Models
{
    /// <summary>
    /// 系统日志表 - 用于审计追踪用户操作
    /// </summary>
    public class SystemLog
    {
        /// <summary>
        /// 日志ID - 主键，自增，bigint类型支持大量日志
        /// </summary>
        public long LogId { get; set; }

        /// <summary>
        /// 日志时间 - 操作发生的时间
        /// </summary>
        public DateTime LogTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 用户ID - 外键关联用户表，可为空（系统操作时）
        /// </summary>
        public int? UserId { get; set; }

        /// <summary>
        /// 操作 - 用户执行的操作描述
        /// </summary>
        public string Action { get; set; } = string.Empty;

        /// <summary>
        /// 详情 - 操作的详细内容
        /// </summary>
        public string? Details { get; set; }

        /// <summary>
        /// IP地址 - 用户操作时所在的IP地址
        /// </summary>
        public string? IPAddress { get; set; }

        /// <summary>
        /// 关联的用户实体
        /// </summary>
        public User? User { get; set; }
    }
}
