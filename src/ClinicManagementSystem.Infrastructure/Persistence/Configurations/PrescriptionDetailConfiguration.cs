using ClinicManagementSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicManagementSystem.Infrastructure.Persistence.Configurations;

public class PrescriptionDetailConfiguration : IEntityTypeConfiguration<PrescriptionDetail>
{
    public void Configure(EntityTypeBuilder<PrescriptionDetail> builder)
    {
        builder.ToTable("PrescriptionDetails");

        builder.HasKey(pd => pd.PrescriptionDetailId);

        builder.Property(pd => pd.DrugName)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(pd => pd.Strength)
            .HasMaxLength(50);

        builder.Property(pd => pd.Dosage)
            .HasMaxLength(100);

        builder.Property(pd => pd.Duration)
            .HasMaxLength(50);

        builder.Property(pd => pd.Frequency)
            .HasMaxLength(50);

        builder.Property(pd => pd.Quantity)
            .HasMaxLength(50);

        builder.Property(pd => pd.CreatedAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        // Relationships
        builder.HasOne(pd => pd.Prescription)
            .WithMany(p => p.PrescriptionDetails)
            .HasForeignKey(pd => pd.PrescriptionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(pd => pd.Drug)
            .WithMany()
            .HasForeignKey(pd => pd.DrugId)
            .OnDelete(DeleteBehavior.SetNull);

        // Indexes
        builder.HasIndex(pd => pd.PrescriptionId);
    }
}
