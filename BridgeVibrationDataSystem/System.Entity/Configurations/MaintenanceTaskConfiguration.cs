using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Entity.Models;

namespace System.Entity.Configurations
{
    public class MaintenanceTaskConfiguration : IEntityTypeConfiguration<MaintenanceTask>
    {
        public void Configure(EntityTypeBuilder<MaintenanceTask> builder)
        {
            builder.ToTable("MaintenanceTask");
            builder.HasKey(mt => mt.TaskId);
            builder.Property(mt => mt.TaskId).ValueGeneratedOnAdd();
            builder.Property(mt => mt.Title).IsRequired().HasMaxLength(200);
            builder.Property(mt => mt.Description).HasMaxLength(500);
            builder.Property(mt => mt.Priority).IsRequired().HasMaxLength(20);
            builder.Property(mt => mt.Status).IsRequired().HasMaxLength(20);
            builder.Property(mt => mt.CreatedAt).IsRequired().HasDefaultValueSql("GETDATE()");
            builder.Property(mt => mt.CompletionNotes).HasMaxLength(500);

            // 禁用所有级联
            builder.HasOne(mt => mt.Bridge)
                .WithMany(b => b.MaintenanceTasks)
                .HasForeignKey(mt => mt.BridgeId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(mt => mt.AssignedUser)
                .WithMany(u => u.AssignedTasks)
                .HasForeignKey(mt => mt.AssignedTo)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(mt => mt.Creator)
                .WithMany(u => u.CreatedTasks)
                .HasForeignKey(mt => mt.CreatedBy)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
