using ClinicManagementSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicManagementSystem.Infrastructure.Persistence.Configurations;

public class PatientConfiguration : IEntityTypeConfiguration<Patient>
{
    public void Configure(EntityTypeBuilder<Patient> builder)
    {
        builder.ToTable("Patients");

        builder.HasKey(p => p.PatientId);

        builder.Property(p => p.PatientNumber)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(p => p.FirstName)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(p => p.LastName)
            .HasMaxLength(100);

        builder.Property(p => p.Gender)
            .HasMaxLength(10);

        builder.Property(p => p.BloodGroup)
            .HasMaxLength(5);

        builder.Property(p => p.Phone)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(p => p.Email)
            .HasMaxLength(100);

        builder.Property(p => p.City)
            .HasMaxLength(100);

        builder.Property(p => p.State)
            .HasMaxLength(100);

        builder.Property(p => p.PinCode)
            .HasMaxLength(10);

        builder.Property(p => p.EmergencyContactName)
            .HasMaxLength(100);

        builder.Property(p => p.EmergencyContactPhone)
            .HasMaxLength(20);

        builder.Property(p => p.EmergencyContactRelation)
            .HasMaxLength(50);

        // JSONB columns
        builder.Property(p => p.Allergies)
            .HasColumnType("jsonb");

        builder.Property(p => p.ChronicConditions)
            .HasColumnType("jsonb");

        builder.Property(p => p.PastSurgeries)
            .HasColumnType("jsonb");

        builder.Property(p => p.FamilyHistory)
            .HasColumnType("jsonb");

        builder.Property(p => p.TotalVisits)
            .HasDefaultValue(0);

        builder.Property(p => p.Status)
            .HasMaxLength(20)
            .IsRequired()
            .HasDefaultValue("Active");

        builder.Property(p => p.CreatedAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(p => p.UpdatedAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        // Relationships
        builder.HasOne(p => p.Tenant)
            .WithMany(t => t.Patients)
            .HasForeignKey(p => p.TenantId)
            .OnDelete(DeleteBehavior.Cascade);

        // Indexes
        builder.HasIndex(p => p.TenantId);
        builder.HasIndex(p => new { p.TenantId, p.PatientNumber }).IsUnique();
        builder.HasIndex(p => new { p.TenantId, p.Phone });
    }
}
