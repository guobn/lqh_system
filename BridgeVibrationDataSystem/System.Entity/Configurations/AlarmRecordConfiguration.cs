using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Entity.Models;

namespace System.Entity.Configurations
{
    public class AlarmRecordConfiguration : IEntityTypeConfiguration<AlarmRecord>
    {
        public void Configure(EntityTypeBuilder<AlarmRecord> builder)
        {
            builder.ToTable("AlarmRecord");
            builder.HasKey(ar => ar.AlarmId);
            builder.Property(ar => ar.AlarmId).ValueGeneratedOnAdd();
            builder.Property(ar => ar.AlarmTime).IsRequired().HasDefaultValueSql("GETDATE()");
            builder.Property(ar => ar.AlarmLevel).IsRequired().HasMaxLength(20);
            builder.Property(ar => ar.AlarmType).IsRequired().HasMaxLength(50);
            builder.Property(ar => ar.Message).HasMaxLength(500);
            builder.Property(ar => ar.Value).HasColumnType("DECIMAL(18,6)");
            builder.Property(ar => ar.Threshold).HasColumnType("DECIMAL(18,6)");
            builder.Property(ar => ar.IsAcknowledged).IsRequired().HasDefaultValue(false);
            builder.Property(ar => ar.Resolved).IsRequired().HasDefaultValue(false);
            builder.Property(ar => ar.Resolution).HasMaxLength(500);

            // Bridge删除时级联删除报警记录
            builder.HasOne(ar => ar.Bridge)
                .WithMany(b => b.AlarmRecords)
                .HasForeignKey(ar => ar.BridgeId)
                .OnDelete(DeleteBehavior.Cascade);

            // 其他外键禁用级联，避免多重级联路径
            builder.HasOne(ar => ar.Sensor)
                .WithMany(s => s.AlarmRecords)
                .HasForeignKey(ar => ar.SensorId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(ar => ar.AcknowledgedUser)
                .WithMany(u => u.AcknowledgedAlarms)
                .HasForeignKey(ar => ar.AcknowledgedBy)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
