using ClinicManagementSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicManagementSystem.Infrastructure.Persistence.Configurations;

public class DoctorLeaveConfiguration : IEntityTypeConfiguration<DoctorLeave>
{
    public void Configure(EntityTypeBuilder<DoctorLeave> builder)
    {
        builder.ToTable("DoctorLeaves");

        builder.HasKey(dl => dl.LeaveId);

        builder.Property(dl => dl.LeaveType)
            .HasMaxLength(50);

        builder.Property(dl => dl.Reason)
            .HasMaxLength(500);

        builder.Property(dl => dl.CreatedAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        // Relationships
        builder.HasOne(dl => dl.Tenant)
            .WithMany()
            .HasForeignKey(dl => dl.TenantId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(dl => dl.Doctor)
            .WithMany(d => d.Leaves)
            .HasForeignKey(dl => dl.DoctorId)
            .OnDelete(DeleteBehavior.Cascade);

        // Indexes
        builder.HasIndex(dl => new { dl.DoctorId, dl.LeaveDate });
    }
}
