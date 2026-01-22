using ClinicManagementSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicManagementSystem.Infrastructure.Persistence.Configurations;

public class DoctorConfiguration : IEntityTypeConfiguration<Doctor>
{
    public void Configure(EntityTypeBuilder<Doctor> builder)
    {
        builder.ToTable("Doctors");

        builder.HasKey(d => d.DoctorId);

        builder.Property(d => d.Specialization)
            .HasMaxLength(100);

        builder.Property(d => d.Qualification)
            .HasMaxLength(200);

        builder.Property(d => d.RegistrationNumber)
            .HasMaxLength(100);

        builder.Property(d => d.ConsultationFee)
            .HasColumnType("decimal(10,2)")
            .HasDefaultValue(0);

        builder.Property(d => d.FollowUpFee)
            .HasColumnType("decimal(10,2)")
            .HasDefaultValue(0);

        builder.Property(d => d.ConsultationDuration)
            .HasDefaultValue(15);

        builder.Property(d => d.IsAvailableForAppointments)
            .HasDefaultValue(true);

        builder.Property(d => d.TotalConsultations)
            .HasDefaultValue(0);

        builder.Property(d => d.AverageRating)
            .HasColumnType("decimal(3,2)");

        builder.Property(d => d.IsActive)
            .HasDefaultValue(true);

        builder.Property(d => d.CreatedAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(d => d.UpdatedAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        // Relationships
        builder.HasOne(d => d.Tenant)
            .WithMany(t => t.Doctors)
            .HasForeignKey(d => d.TenantId)
            .OnDelete(DeleteBehavior.Cascade);

        // Indexes
        builder.HasIndex(d => d.TenantId);
        builder.HasIndex(d => d.UserId);
        builder.HasIndex(d => new { d.TenantId, d.Specialization });
    }
}
