using ClinicManagementSystem.Domain.Common;

namespace ClinicManagementSystem.Domain.Entities;

/// <summary>
/// Represents a refund processed for a payment
/// </summary>
public class Refund : ITenantEntity
{
    public Guid RefundId { get; set; }
    public Guid TenantId { get; set; }

    public Guid PaymentId { get; set; }
    public Guid InvoiceId { get; set; }

    public DateTime RefundDate { get; set; }
    public decimal RefundAmount { get; set; }
    public string? Reason { get; set; }

    public string? RefundMode { get; set; } // 'Cash', 'BankTransfer'

    public Guid? ApprovedBy { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Guid? CreatedBy { get; set; }

    // Navigation Properties
    public Tenant Tenant { get; set; } = null!;
    public Payment Payment { get; set; } = null!;
    public InvoiceHeader Invoice { get; set; } = null!;
    public User? ApprovedByUser { get; set; }
}
