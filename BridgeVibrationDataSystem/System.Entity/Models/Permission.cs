namespace System.Entity.Models
{
    /// <summary>
    /// 权限表 - 存储系统中的操作权限
    /// </summary>
    public class Permission
    {
        /// <summary>
        /// 权限ID - 主键，自增
        /// </summary>
        public int PermissionId { get; set; }

        /// <summary>
        /// 权限名称 - 如：ViewDashboard、ManageUsers等
        /// </summary>
        public string PermissionName { get; set; } = string.Empty;

        /// <summary>
        /// 权限描述 - 说明该权限的具体操作内容
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// 角色权限关联列表 - 一个权限可分配给多个角色
        /// </summary>
        public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
    }
}
