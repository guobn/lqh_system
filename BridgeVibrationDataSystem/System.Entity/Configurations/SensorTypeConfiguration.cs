using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Entity.Models;

namespace System.Entity.Configurations
{
    /// <summary>
    /// 传感器类型表配置
    /// </summary>
    public class SensorTypeConfiguration : IEntityTypeConfiguration<SensorType>
    {
        public void Configure(EntityTypeBuilder<SensorType> builder)
        {
            // 表名
            builder.ToTable("SensorType");

            // 主键
            builder.HasKey(st => st.SensorTypeId);

            // 属性配置
            builder.Property(st => st.SensorTypeId)
                .ValueGeneratedOnAdd();

            builder.Property(st => st.TypeName)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(st => st.Unit)
                .HasMaxLength(20);

            builder.Property(st => st.Description)
                .HasMaxLength(200);

            // 唯一索引
            builder.HasIndex(st => st.TypeName)
                .IsUnique();
        }
    }
}
