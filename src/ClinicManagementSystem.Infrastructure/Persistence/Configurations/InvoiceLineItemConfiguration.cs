using ClinicManagementSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicManagementSystem.Infrastructure.Persistence.Configurations;

public class InvoiceLineItemConfiguration : IEntityTypeConfiguration<InvoiceLineItem>
{
    public void Configure(EntityTypeBuilder<InvoiceLineItem> builder)
    {
        builder.ToTable("InvoiceLineItems");

        builder.HasKey(li => li.LineItemId);

        builder.Property(li => li.ItemType)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(li => li.ItemDescription)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(li => li.Quantity)
            .HasColumnType("decimal(10,2)")
            .HasDefaultValue(1);

        builder.Property(li => li.UnitPrice)
            .HasColumnType("decimal(10,2)")
            .IsRequired();

        builder.Property(li => li.Amount)
            .HasColumnType("decimal(10,2)")
            .IsRequired();

        builder.Property(li => li.CreatedAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        // Relationships
        builder.HasOne(li => li.Invoice)
            .WithMany(i => i.LineItems)
            .HasForeignKey(li => li.InvoiceId)
            .OnDelete(DeleteBehavior.Cascade);

        // Indexes
        builder.HasIndex(li => li.InvoiceId);
    }
}
