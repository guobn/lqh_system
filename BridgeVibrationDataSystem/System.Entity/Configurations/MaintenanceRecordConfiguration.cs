using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Entity.Models;

namespace System.Entity.Configurations
{
    public class MaintenanceRecordConfiguration : IEntityTypeConfiguration<MaintenanceRecord>
    {
        public void Configure(EntityTypeBuilder<MaintenanceRecord> builder)
        {
            builder.ToTable("MaintenanceRecord");
            builder.HasKey(mr => mr.RecordId);
            builder.Property(mr => mr.RecordId).ValueGeneratedOnAdd();
            builder.Property(mr => mr.MaintenanceDate).IsRequired();
            builder.Property(mr => mr.MaintenanceType).IsRequired().HasMaxLength(50);
            builder.Property(mr => mr.Description).IsRequired().HasMaxLength(1000);
            builder.Property(mr => mr.PerformedBy).HasMaxLength(200);
            builder.Property(mr => mr.Cost).HasColumnType("DECIMAL(10,2)");
            builder.Property(mr => mr.Attachments).HasMaxLength(500);
            builder.Property(mr => mr.CreatedAt).IsRequired().HasDefaultValueSql("GETDATE()");

            // 禁用所有级联，避免多重级联路径
            builder.HasOne(mr => mr.Bridge)
                .WithMany(b => b.MaintenanceRecords)
                .HasForeignKey(mr => mr.BridgeId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(mr => mr.MaintenanceTask)
                .WithMany(mt => mt.MaintenanceRecords)
                .HasForeignKey(mr => mr.TaskId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
