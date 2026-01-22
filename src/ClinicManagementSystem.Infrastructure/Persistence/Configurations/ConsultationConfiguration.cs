using ClinicManagementSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicManagementSystem.Infrastructure.Persistence.Configurations;

public class ConsultationConfiguration : IEntityTypeConfiguration<Consultation>
{
    public void Configure(EntityTypeBuilder<Consultation> builder)
    {
        builder.ToTable("Consultations");

        builder.HasKey(c => c.ConsultationId);

        // JSONB columns
        builder.Property(c => c.Vitals)
            .HasColumnType("jsonb");

        builder.Property(c => c.DiagnosisCodes)
            .HasColumnType("jsonb");

        builder.Property(c => c.Attachments)
            .HasColumnType("jsonb");

        builder.Property(c => c.FollowUpRequired)
            .HasDefaultValue(false);

        builder.Property(c => c.Status)
            .HasMaxLength(20)
            .IsRequired()
            .HasDefaultValue("Completed");

        builder.Property(c => c.ConsultationTime)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(c => c.CreatedAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(c => c.UpdatedAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        // Relationships
        builder.HasOne(c => c.Tenant)
            .WithMany()
            .HasForeignKey(c => c.TenantId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(c => c.Patient)
            .WithMany(p => p.Consultations)
            .HasForeignKey(c => c.PatientId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(c => c.Doctor)
            .WithMany(d => d.Consultations)
            .HasForeignKey(c => c.DoctorId)
            .OnDelete(DeleteBehavior.Cascade);

        // Indexes
        builder.HasIndex(c => c.TenantId);
        builder.HasIndex(c => new { c.PatientId, c.ConsultationDate }).IsDescending();
        builder.HasIndex(c => new { c.DoctorId, c.ConsultationDate }).IsDescending();
        builder.HasIndex(c => c.AppointmentId);
    }
}
