using ClinicManagementSystem.Domain.Common;

namespace ClinicManagementSystem.Domain.Entities;

/// <summary>
/// Represents a payment made against an invoice
/// </summary>
public class Payment : BaseEntity, ITenantEntity
{
    public Guid PaymentId { get; set; }
    public Guid TenantId { get; set; }

    public Guid InvoiceId { get; set; }
    public Guid PatientId { get; set; }

    public DateTime PaymentDate { get; set; }
    public decimal Amount { get; set; }

    public string PaymentMode { get; set; } = string.Empty; // 'Cash', 'UPI', 'Card', 'NetBanking', 'Cheque'

    // Transaction Details
    public string? TransactionId { get; set; } // UPI/Card transaction ID
    public string? ReferenceNumber { get; set; } // Cheque number, etc.

    public string? Notes { get; set; }

    // Audit
    public Guid? ReceivedBy { get; set; }

    // Navigation Properties
    public Tenant Tenant { get; set; } = null!;
    public InvoiceHeader Invoice { get; set; } = null!;
    public Patient Patient { get; set; } = null!;
    public User? ReceivedByUser { get; set; }
    public ICollection<Refund> Refunds { get; set; } = new List<Refund>();
}
