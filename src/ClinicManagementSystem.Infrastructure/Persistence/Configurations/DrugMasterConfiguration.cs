using ClinicManagementSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicManagementSystem.Infrastructure.Persistence.Configurations;

public class DrugMasterConfiguration : IEntityTypeConfiguration<DrugMaster>
{
    public void Configure(EntityTypeBuilder<DrugMaster> builder)
    {
        builder.ToTable("DrugMaster");

        builder.HasKey(dm => dm.DrugId);

        builder.Property(dm => dm.DrugName)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(dm => dm.GenericName)
            .HasMaxLength(200);

        builder.Property(dm => dm.DrugType)
            .HasMaxLength(50);

        builder.Property(dm => dm.Strength)
            .HasMaxLength(50);

        builder.Property(dm => dm.Manufacturer)
            .HasMaxLength(200);

        builder.Property(dm => dm.DefaultDosage)
            .HasMaxLength(100);

        builder.Property(dm => dm.DefaultDuration)
            .HasMaxLength(50);

        builder.Property(dm => dm.IsActive)
            .HasDefaultValue(true);

        builder.Property(dm => dm.CreatedAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(dm => dm.UpdatedAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        // Relationships
        builder.HasOne(dm => dm.Tenant)
            .WithMany()
            .HasForeignKey(dm => dm.TenantId)
            .OnDelete(DeleteBehavior.Cascade);

        // Indexes
        builder.HasIndex(dm => dm.DrugName);
        builder.HasIndex(dm => dm.TenantId);
    }
}
