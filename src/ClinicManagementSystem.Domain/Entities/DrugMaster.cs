using ClinicManagementSystem.Domain.Common;

namespace ClinicManagementSystem.Domain.Entities;

/// <summary>
/// Represents a drug/medicine in the master database
/// Can be global (TenantId is null) or clinic-specific
/// </summary>
public class DrugMaster : BaseEntity
{
    public Guid DrugId { get; set; }
    public Guid? TenantId { get; set; } // Null for global drugs

    public string DrugName { get; set; } = string.Empty;
    public string? GenericName { get; set; }
    public string? DrugType { get; set; } // 'Tablet', 'Capsule', 'Syrup', 'Injection', 'Ointment'
    public string? Strength { get; set; } // '500mg', '10ml'
    public string? Manufacturer { get; set; }

    // Default Usage
    public string? DefaultDosage { get; set; } // '1-0-1'
    public string? DefaultDuration { get; set; } // '5 days'
    public string? DefaultInstructions { get; set; } // 'After food'

    public bool IsActive { get; set; } = true;

    // Navigation Properties
    public Tenant? Tenant { get; set; }
}
