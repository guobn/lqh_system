using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Entity.Models;

namespace System.Entity.Configurations
{
    public class SensorConfiguration : IEntityTypeConfiguration<Sensor>
    {
        public void Configure(EntityTypeBuilder<Sensor> builder)
        {
            builder.ToTable("Sensor");
            builder.HasKey(s => s.SensorId);
            builder.Property(s => s.SensorId).ValueGeneratedOnAdd();
            builder.Property(s => s.SensorCode).IsRequired().HasMaxLength(50);
            builder.Property(s => s.Location).HasMaxLength(100);
            builder.Property(s => s.Status).IsRequired().HasMaxLength(20).HasDefaultValue("Active");
            builder.Property(s => s.MinRange).HasColumnType("DECIMAL(18,6)");
            builder.Property(s => s.MaxRange).HasColumnType("DECIMAL(18,6)");
            builder.Property(s => s.Remarks).HasMaxLength(200);
            builder.HasIndex(s => s.SensorCode).IsUnique();

            builder.HasOne(s => s.SensorType)
                .WithMany(st => st.Sensors)
                .HasForeignKey(s => s.SensorTypeId)
                .OnDelete(DeleteBehavior.NoAction);

            // Bridge删除时级联删除Sensor
            builder.HasOne(s => s.Bridge)
                .WithMany(b => b.Sensors)
                .HasForeignKey(s => s.BridgeId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
