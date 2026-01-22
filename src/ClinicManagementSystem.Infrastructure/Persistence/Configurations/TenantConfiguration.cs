using ClinicManagementSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicManagementSystem.Infrastructure.Persistence.Configurations;

public class TenantConfiguration : IEntityTypeConfiguration<Tenant>
{
    public void Configure(EntityTypeBuilder<Tenant> builder)
    {
        builder.ToTable("Tenants");

        builder.HasKey(t => t.TenantId);

        builder.Property(t => t.TenantCode)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(t => t.ClinicName)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(t => t.ClinicType)
            .HasMaxLength(50);

        builder.Property(t => t.Email)
            .HasMaxLength(100);

        builder.Property(t => t.Phone)
            .HasMaxLength(20);

        builder.Property(t => t.City)
            .HasMaxLength(100);

        builder.Property(t => t.State)
            .HasMaxLength(100);

        builder.Property(t => t.Country)
            .HasMaxLength(100);

        builder.Property(t => t.PinCode)
            .HasMaxLength(10);

        builder.Property(t => t.SubscriptionPlan)
            .HasMaxLength(50);

        builder.Property(t => t.SubscriptionStatus)
            .HasMaxLength(20)
            .IsRequired()
            .HasDefaultValue("Active");

        builder.Property(t => t.MaxUsers)
            .HasDefaultValue(5);

        builder.Property(t => t.MaxPatientsPerMonth)
            .HasDefaultValue(500);

        // JSONB column for PostgreSQL
        builder.Property(t => t.Settings)
            .HasColumnType("jsonb");

        builder.Property(t => t.IsActive)
            .HasDefaultValue(true);

        builder.Property(t => t.CreatedAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(t => t.UpdatedAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        // Indexes
        builder.HasIndex(t => t.TenantCode)
            .IsUnique();

        builder.HasIndex(t => new { t.SubscriptionStatus, t.IsActive });
    }
}
