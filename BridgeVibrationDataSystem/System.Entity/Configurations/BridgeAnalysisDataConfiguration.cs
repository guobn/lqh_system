using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Entity.Models;

namespace System.Entity.Configurations
{
    public class BridgeAnalysisDataConfiguration : IEntityTypeConfiguration<BridgeAnalysisData>
    {
        public void Configure(EntityTypeBuilder<BridgeAnalysisData> builder)
        {
            builder.ToTable("BridgeAnalysisData");
            builder.HasKey(bad => bad.AnalysisId);
            builder.Property(bad => bad.AnalysisId).ValueGeneratedOnAdd();
            builder.Property(bad => bad.AnalysisTime).IsRequired().HasDefaultValueSql("GETDATE()");
            builder.Property(bad => bad.StartTime).IsRequired();
            builder.Property(bad => bad.EndTime).IsRequired();
            builder.Property(bad => bad.HealthIndex).HasColumnType("DECIMAL(5,2)");
            builder.Property(bad => bad.FrequencyScore).HasColumnType("DECIMAL(5,2)");
            builder.Property(bad => bad.StrainScore).HasColumnType("DECIMAL(5,2)");
            builder.Property(bad => bad.DisplacementScore).HasColumnType("DECIMAL(5,2)");
            builder.Property(bad => bad.AccelerationScore).HasColumnType("DECIMAL(5,2)");
            builder.Property(bad => bad.WindScore).HasColumnType("DECIMAL(5,2)");
            builder.Property(bad => bad.TrafficScore).HasColumnType("DECIMAL(5,2)");

            // Bridge删除时级联删除分析数据
            builder.HasOne(bad => bad.Bridge)
                .WithMany(b => b.AnalysisData)
                .HasForeignKey(bad => bad.BridgeId)
                .OnDelete(DeleteBehavior.Cascade);

            // 其他外键禁用级联
            builder.HasOne(bad => bad.AnalysisType)
                .WithMany(at => at.BridgeAnalysisData)
                .HasForeignKey(bad => bad.AnalysisTypeId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(bad => bad.Creator)
                .WithMany(u => u.CreatedAnalysisData)
                .HasForeignKey(bad => bad.CreatedBy)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
