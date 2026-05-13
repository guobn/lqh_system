using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Entity.Models;

namespace System.Entity.Configurations
{
    public class SystemLogConfiguration : IEntityTypeConfiguration<SystemLog>
    {
        public void Configure(EntityTypeBuilder<SystemLog> builder)
        {
            builder.ToTable("SystemLog");
            builder.HasKey(sl => sl.LogId);
            builder.Property(sl => sl.LogId).ValueGeneratedOnAdd();
            builder.Property(sl => sl.LogTime).IsRequired().HasDefaultValueSql("GETDATE()");
            builder.Property(sl => sl.Action).IsRequired().HasMaxLength(200);
            builder.Property(sl => sl.IPAddress).HasMaxLength(50);

            // 用户外键禁用级联
            builder.HasOne(sl => sl.User)
                .WithMany(u => u.SystemLogs)
                .HasForeignKey(sl => sl.UserId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
