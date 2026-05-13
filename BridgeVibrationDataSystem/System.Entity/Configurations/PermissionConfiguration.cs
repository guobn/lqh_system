using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Entity.Models;

namespace System.Entity.Configurations
{
    /// <summary>
    /// 权限表配置
    /// </summary>
    public class PermissionConfiguration : IEntityTypeConfiguration<Permission>
    {
        public void Configure(EntityTypeBuilder<Permission> builder)
        {
            // 表名
            builder.ToTable("Permission");

            // 主键
            builder.HasKey(p => p.PermissionId);

            // 属性配置
            builder.Property(p => p.PermissionId)
                .ValueGeneratedOnAdd();

            builder.Property(p => p.PermissionName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(p => p.Description)
                .HasMaxLength(200);

            // 唯一索引
            builder.HasIndex(p => p.PermissionName)
                .IsUnique();
        }
    }
}
