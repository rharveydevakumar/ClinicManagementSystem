using ClinicManagementSystem.Domain.Common;

namespace ClinicManagementSystem.Domain.Entities;

/// <summary>
/// Represents an invoice header for patient billing
/// </summary>
public class InvoiceHeader : BaseEntity, ITenantEntity
{
    public Guid InvoiceId { get; set; }
    public Guid TenantId { get; set; }

    public string InvoiceNumber { get; set; } = string.Empty; // INV-20260107-001
    public DateTime InvoiceDate { get; set; }

    public Guid PatientId { get; set; }
    public Guid? ConsultationId { get; set; }

    // Amounts
    public decimal SubTotal { get; set; } = 0;
    public decimal DiscountPercent { get; set; } = 0;
    public decimal DiscountAmount { get; set; } = 0;
    public decimal TaxPercent { get; set; } = 0;
    public decimal TaxAmount { get; set; } = 0;
    public decimal TotalAmount { get; set; } = 0;
    public decimal PaidAmount { get; set; } = 0;

    // Calculated property (will be computed in database)
    public decimal BalanceAmount => TotalAmount - PaidAmount;

    // Status
    public string PaymentStatus { get; set; } = "Unpaid"; // 'Unpaid', 'Partial', 'Paid', 'Refunded'

    public string? Notes { get; set; }

    // Navigation Properties
    public Tenant Tenant { get; set; } = null!;
    public Patient Patient { get; set; } = null!;
    public Consultation? Consultation { get; set; }
    public ICollection<InvoiceLineItem> LineItems { get; set; } = new List<InvoiceLineItem>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
