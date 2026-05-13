using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Entity.Models;

namespace System.Entity.Configurations
{
    /// <summary>
    /// 桥梁表配置
    /// </summary>
    public class BridgeConfiguration : IEntityTypeConfiguration<Bridge>
    {
        public void Configure(EntityTypeBuilder<Bridge> builder)
        {
            // 表名
            builder.ToTable("Bridge");

            // 主键
            builder.HasKey(b => b.BridgeId);

            // 属性配置
            builder.Property(b => b.BridgeId)
                .ValueGeneratedOnAdd();

            builder.Property(b => b.BridgeName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(b => b.Location)
                .HasMaxLength(200);

            builder.Property(b => b.BridgeType)
                .HasMaxLength(50);

            builder.Property(b => b.Description)
                .HasMaxLength(500);

            builder.Property(b => b.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            builder.Property(b => b.UpdatedAt);

            // 几何与动力参数
            builder.Property(b => b.Length)
                .IsRequired()
                .HasColumnType("DECIMAL(10,2)");

            builder.Property(b => b.Width)
                .IsRequired()
                .HasColumnType("DECIMAL(10,2)");

            builder.Property(b => b.NaturalFrequency)
                .IsRequired()
                .HasColumnType("DECIMAL(10,3)");

            builder.Property(b => b.DampingRatio)
                .IsRequired()
                .HasColumnType("DECIMAL(10,4)");

            builder.Property(b => b.ThermalExpansion)
                .IsRequired()
                .HasColumnType("DECIMAL(20,10)");

            builder.Property(b => b.RoughnessCoeff)
                .IsRequired()
                .HasColumnType("DECIMAL(10,4)");

            // 振动阈值
            builder.Property(b => b.MaxDisplacement)
                .IsRequired()
                .HasColumnType("DECIMAL(10,2)");

            builder.Property(b => b.MaxStrain)
                .IsRequired()
                .HasColumnType("DECIMAL(10,2)");

            builder.Property(b => b.FrequencyLowerBound)
                .IsRequired()
                .HasColumnType("DECIMAL(10,3)");

            builder.Property(b => b.FrequencyUpperBound)
                .IsRequired()
                .HasColumnType("DECIMAL(10,3)");

            builder.Property(b => b.MaxAcceleration)
                .IsRequired()
                .HasColumnType("DECIMAL(10,3)");

            // 环境阈值
            builder.Property(b => b.MinTemperature)
                .IsRequired()
                .HasColumnType("DECIMAL(10,2)");

            builder.Property(b => b.MaxTemperature)
                .IsRequired()
                .HasColumnType("DECIMAL(10,2)");

            builder.Property(b => b.MinHumidity)
                .IsRequired()
                .HasColumnType("DECIMAL(10,2)");

            builder.Property(b => b.MaxHumidity)
                .IsRequired()
                .HasColumnType("DECIMAL(10,2)");

            builder.Property(b => b.MaxWindSpeed)
                .IsRequired()
                .HasColumnType("DECIMAL(10,2)");

            // 交通阈值
            builder.Property(b => b.MaxVehicleCount)
                .IsRequired();

            builder.Property(b => b.MaxAvgSpeed)
                .IsRequired()
                .HasColumnType("DECIMAL(10,2)");

            builder.Property(b => b.MaxTrafficIntensity)
                .IsRequired();
        }
    }
}
