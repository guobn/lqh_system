using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Entity.Models;

namespace System.Entity.Configurations
{
    public class SensorDataConfiguration : IEntityTypeConfiguration<SensorData>
    {
        public void Configure(EntityTypeBuilder<SensorData> builder)
        {
            builder.ToTable("SensorData");
            builder.HasKey(sd => sd.DataId);
            builder.Property(sd => sd.DataId).ValueGeneratedOnAdd();
            builder.Property(sd => sd.RecordTime).IsRequired();
            builder.Property(sd => sd.ValueFloat1).HasColumnType("DECIMAL(18,6)");
            builder.Property(sd => sd.ValueFloat2).HasColumnType("DECIMAL(18,6)");
            builder.Property(sd => sd.ValueFloat3).HasColumnType("DECIMAL(18,6)");
            builder.Property(sd => sd.ValueFloat4).HasColumnType("DECIMAL(18,6)");
            builder.Property(sd => sd.ValueFloat5).HasColumnType("DECIMAL(18,6)");
            builder.Property(sd => sd.ValueFloat6).HasColumnType("DECIMAL(18,6)");
            builder.Property(sd => sd.Status).HasMaxLength(20);
            builder.HasIndex(sd => sd.RecordTime).HasDatabaseName("IX_SensorData_RecordTime");
            builder.HasIndex(sd => sd.SensorId).HasDatabaseName("IX_SensorData_SensorId");

            // Sensor删除时级联删除数据
            builder.HasOne(sd => sd.Sensor)
                .WithMany(s => s.SensorData)
                .HasForeignKey(sd => sd.SensorId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
