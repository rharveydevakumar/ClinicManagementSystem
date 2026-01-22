using ClinicManagementSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicManagementSystem.Infrastructure.Persistence.Configurations;

public class StaffAttendanceConfiguration : IEntityTypeConfiguration<StaffAttendance>
{
    public void Configure(EntityTypeBuilder<StaffAttendance> builder)
    {
        builder.ToTable("StaffAttendances");

        builder.HasKey(sa => sa.AttendanceId);

        builder.Property(sa => sa.BiometricDeviceId)
            .HasMaxLength(100);

        builder.Property(sa => sa.CheckInMethod)
            .HasMaxLength(20);

        builder.Property(sa => sa.CheckOutMethod)
            .HasMaxLength(20);

        builder.Property(sa => sa.TotalHours)
            .HasColumnType("decimal(5,2)");

        builder.Property(sa => sa.Status)
            .HasMaxLength(20);

        builder.Property(sa => sa.CreatedAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(sa => sa.UpdatedAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        // Relationships
        builder.HasOne(sa => sa.Tenant)
            .WithMany()
            .HasForeignKey(sa => sa.TenantId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(sa => sa.User)
            .WithMany()
            .HasForeignKey(sa => sa.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Indexes
        builder.HasIndex(sa => new { sa.UserId, sa.AttendanceDate }).IsUnique();
        builder.HasIndex(sa => new { sa.TenantId, sa.AttendanceDate });
    }
}
