namespace System.Entity.Models
{
    /// <summary>
    /// 用户角色关联表 - 实现用户与角色的多对多关系
    /// </summary>
    public class UserRole
    {
        /// <summary>
        /// 用户角色关联ID - 主键，自增
        /// </summary>
        public int UserRoleId { get; set; }

        /// <summary>
        /// 用户ID - 外键关联用户表
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// 角色ID - 外键关联角色表
        /// </summary>
        public int RoleId { get; set; }

        /// <summary>
        /// 关联的用户实体
        /// </summary>
        public User User { get; set; } = null!;

        /// <summary>
        /// 关联的角色实体
        /// </summary>
        public Role Role { get; set; } = null!;
    }
}
