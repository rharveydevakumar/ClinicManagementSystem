namespace ClinicManagementSystem.Domain.Entities;

/// <summary>
/// Represents individual medicine line items in a prescription
/// </summary>
public class PrescriptionDetail
{
    public Guid PrescriptionDetailId { get; set; }
    public Guid PrescriptionId { get; set; }

    public Guid? DrugId { get; set; }

    // Drug Information (denormalized for historical record)
    public string DrugName { get; set; } = string.Empty;
    public string? Strength { get; set; }

    // Dosage
    public string? Dosage { get; set; } // '1-0-1' (Morning-Afternoon-Night)
    public string? Duration { get; set; } // '5 days', '1 week'
    public string? Frequency { get; set; } // 'Daily', 'Twice a day', 'As needed'
    public string? Quantity { get; set; } // '15 tablets'

    // Instructions
    public string? Instructions { get; set; } // 'After food', 'Before sleep'

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation Properties
    public Prescription Prescription { get; set; } = null!;
    public DrugMaster? Drug { get; set; }
}
