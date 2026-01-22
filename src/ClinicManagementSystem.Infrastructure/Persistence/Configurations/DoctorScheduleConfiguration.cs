using ClinicManagementSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicManagementSystem.Infrastructure.Persistence.Configurations;

public class DoctorScheduleConfiguration : IEntityTypeConfiguration<DoctorSchedule>
{
    public void Configure(EntityTypeBuilder<DoctorSchedule> builder)
    {
        builder.ToTable("DoctorSchedules");

        builder.HasKey(ds => ds.ScheduleId);

        builder.Property(ds => ds.DayOfWeek)
            .IsRequired();

        builder.Property(ds => ds.SlotDuration)
            .HasDefaultValue(15);

        builder.Property(ds => ds.MaxPatientsPerSlot)
            .HasDefaultValue(1);

        builder.Property(ds => ds.IsActive)
            .HasDefaultValue(true);

        builder.Property(ds => ds.CreatedAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(ds => ds.UpdatedAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        // Relationships
        builder.HasOne(ds => ds.Tenant)
            .WithMany()
            .HasForeignKey(ds => ds.TenantId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(ds => ds.Doctor)
            .WithMany(d => d.Schedules)
            .HasForeignKey(ds => ds.DoctorId)
            .OnDelete(DeleteBehavior.Cascade);

        // Indexes
        builder.HasIndex(ds => new { ds.DoctorId, ds.DayOfWeek });
    }
}
