using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Entity.Models;

namespace System.Entity.Configurations
{
    /// <summary>
    /// 分析类型表配置
    /// </summary>
    public class AnalysisTypeConfiguration : IEntityTypeConfiguration<AnalysisType>
    {
        public void Configure(EntityTypeBuilder<AnalysisType> builder)
        {
            // 表名
            builder.ToTable("AnalysisType");

            // 主键
            builder.HasKey(at => at.AnalysisTypeId);

            // 属性配置
            builder.Property(at => at.AnalysisTypeId)
                .ValueGeneratedOnAdd();

            builder.Property(at => at.TypeName)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(at => at.Description)
                .HasMaxLength(200);

            builder.Property(at => at.IntervalDays);

            // 唯一索引
            builder.HasIndex(at => at.TypeName)
                .IsUnique();
        }
    }
}
