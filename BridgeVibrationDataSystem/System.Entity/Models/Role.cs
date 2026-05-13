namespace System.Entity.Models
{
    /// <summary>
    /// 角色表 - 存储系统中的用户角色信息
    /// </summary>
    public class Role
    {
        /// <summary>
        /// 角色ID - 主键，自增
        /// </summary>
        public int RoleId { get; set; }

        /// <summary>
        /// 角色名称 - 如：系统管理员、数据监测工程师等
        /// </summary>
        public string RoleName { get; set; } = string.Empty;

        /// <summary>
        /// 角色描述 - 说明该角色的职责范围
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// 用户角色关联列表 - 一个角色可分配给多个用户
        /// </summary>
        public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();

        /// <summary>
        /// 角色权限关联列表 - 一个角色拥有多个权限
        /// </summary>
        public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
    }
}
