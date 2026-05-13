namespace System.Entity.Models
{
    /// <summary>
    /// 角色权限关联表 - 实现角色与权限的多对多关系
    /// </summary>
    public class RolePermission
    {
        /// <summary>
        /// 角色权限关联ID - 主键，自增
        /// </summary>
        public int RolePermissionId { get; set; }

        /// <summary>
        /// 角色ID - 外键关联角色表
        /// </summary>
        public int RoleId { get; set; }

        /// <summary>
        /// 权限ID - 外键关联权限表
        /// </summary>
        public int PermissionId { get; set; }

        /// <summary>
        /// 关联的角色实体
        /// </summary>
        public Role Role { get; set; } = null!;

        /// <summary>
        /// 关联的权限实体
        /// </summary>
        public Permission Permission { get; set; } = null!;
    }
}
