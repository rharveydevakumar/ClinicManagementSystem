namespace ClinicManagementSystem.Domain.Entities;

/// <summary>
/// Represents line items in an invoice (services, procedures, medicines, etc.)
/// </summary>
public class InvoiceLineItem
{
    public Guid LineItemId { get; set; }
    public Guid InvoiceId { get; set; }

    public string ItemType { get; set; } = string.Empty; // 'Consultation', 'Procedure', 'LabTest', 'Medicine', 'Other'
    public string ItemDescription { get; set; } = string.Empty;

    public decimal Quantity { get; set; } = 1;
    public decimal UnitPrice { get; set; }
    public decimal Amount { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation Properties
    public InvoiceHeader Invoice { get; set; } = null!;
}
