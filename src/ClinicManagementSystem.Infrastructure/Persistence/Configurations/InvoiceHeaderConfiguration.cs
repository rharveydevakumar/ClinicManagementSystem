using ClinicManagementSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicManagementSystem.Infrastructure.Persistence.Configurations;

public class InvoiceHeaderConfiguration : IEntityTypeConfiguration<InvoiceHeader>
{
    public void Configure(EntityTypeBuilder<InvoiceHeader> builder)
    {
        builder.ToTable("InvoiceHeaders");

        builder.HasKey(i => i.InvoiceId);

        builder.Property(i => i.InvoiceNumber)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(i => i.SubTotal)
            .HasColumnType("decimal(10,2)")
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(i => i.DiscountPercent)
            .HasColumnType("decimal(5,2)")
            .HasDefaultValue(0);

        builder.Property(i => i.DiscountAmount)
            .HasColumnType("decimal(10,2)")
            .HasDefaultValue(0);

        builder.Property(i => i.TaxPercent)
            .HasColumnType("decimal(5,2)")
            .HasDefaultValue(0);

        builder.Property(i => i.TaxAmount)
            .HasColumnType("decimal(10,2)")
            .HasDefaultValue(0);

        builder.Property(i => i.TotalAmount)
            .HasColumnType("decimal(10,2)")
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(i => i.PaidAmount)
            .HasColumnType("decimal(10,2)")
            .HasDefaultValue(0);

        builder.Property(i => i.PaymentStatus)
            .HasMaxLength(20)
            .IsRequired()
            .HasDefaultValue("Unpaid");

        builder.Property(i => i.CreatedAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(i => i.UpdatedAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        // Ignore computed property
        builder.Ignore(i => i.BalanceAmount);

        // Relationships
        builder.HasOne(i => i.Tenant)
            .WithMany()
            .HasForeignKey(i => i.TenantId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(i => i.Patient)
            .WithMany(p => p.Invoices)
            .HasForeignKey(i => i.PatientId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(i => i.Consultation)
            .WithMany()
            .HasForeignKey(i => i.ConsultationId)
            .OnDelete(DeleteBehavior.SetNull);

        // Indexes
        builder.HasIndex(i => i.TenantId);
        builder.HasIndex(i => new { i.TenantId, i.InvoiceNumber }).IsUnique();
        builder.HasIndex(i => i.PatientId);
        builder.HasIndex(i => new { i.TenantId, i.InvoiceDate }).IsDescending();
        builder.HasIndex(i => new { i.TenantId, i.PaymentStatus });
    }
}
