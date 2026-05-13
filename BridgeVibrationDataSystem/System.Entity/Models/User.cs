namespace System.Entity.Models
{
    /// <summary>
    /// 用户表 - 存储系统用户信息
    /// </summary>
    public class User
    {
        /// <summary>
        /// 用户ID - 主键，自增
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// 用户名 - 登录账号，唯一
        /// </summary>
        public string Username { get; set; } = string.Empty;

        /// <summary>
        /// 密码哈希 - 存储加密后的密码
        /// </summary>
        public string PasswordHash { get; set; } = string.Empty;

        /// <summary>
        /// 用户全名 - 真实姓名
        /// </summary>
        public string? FullName { get; set; }

        /// <summary>
        /// 电子邮箱
        /// </summary>
        public string? Email { get; set; }

        /// <summary>
        /// 联系电话
        /// </summary>
        public string? Phone { get; set; }

        /// <summary>
        /// 是否激活 - 控制用户能否登录系统
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// 创建时间 - 用户注册时间
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// 最后登录时间
        /// </summary>
        public DateTime? LastLoginAt { get; set; }

        /// <summary>
        /// 用户角色关联列表 - 一个用户可拥有多个角色
        /// </summary>
        public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();

        /// <summary>
        /// 创建的分析数据列表
        /// </summary>
        public ICollection<BridgeAnalysisData> CreatedAnalysisData { get; set; } = new List<BridgeAnalysisData>();

        /// <summary>
        /// 确认的报警记录列表
        /// </summary>
        public ICollection<AlarmRecord> AcknowledgedAlarms { get; set; } = new List<AlarmRecord>();

        /// <summary>
        /// 分配的养护任务列表
        /// </summary>
        public ICollection<MaintenanceTask> AssignedTasks { get; set; } = new List<MaintenanceTask>();

        /// <summary>
        /// 创建的养护任务列表
        /// </summary>
        public ICollection<MaintenanceTask> CreatedTasks { get; set; } = new List<MaintenanceTask>();

        /// <summary>
        /// 系统日志列表
        /// </summary>
        public ICollection<SystemLog> SystemLogs { get; set; } = new List<SystemLog>();
    }
}
