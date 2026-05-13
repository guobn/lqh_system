using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Entity.Models;

namespace System.Entity.Configurations
{
    /// <summary>
    /// 角色表配置
    /// </summary>
    public class RoleConfiguration : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> builder)
        {
            // 表名
            builder.ToTable("Role");

            // 主键
            builder.HasKey(r => r.RoleId);

            // 属性配置
            builder.Property(r => r.RoleId)
                .ValueGeneratedOnAdd();

            builder.Property(r => r.RoleName)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(r => r.Description)
                .HasMaxLength(200);

            // 唯一索引
            builder.HasIndex(r => r.RoleName)
                .IsUnique();
        }
    }
}
