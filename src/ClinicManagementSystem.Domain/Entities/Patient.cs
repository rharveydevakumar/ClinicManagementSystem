using ClinicManagementSystem.Domain.Common;

namespace ClinicManagementSystem.Domain.Entities;

/// <summary>
/// Represents a patient registered in the clinic
/// </summary>
public class Patient : BaseEntity, ITenantEntity
{
    public Guid PatientId { get; set; }
    public Guid TenantId { get; set; }

    // Unique Identifier
    public string PatientNumber { get; set; } = string.Empty; // Auto-generated: PT-20260107-001

    // Personal Information
    public string FirstName { get; set; } = string.Empty;
    public string? LastName { get; set; }
    public string? Gender { get; set; } // 'Male', 'Female', 'Other'
    public DateTime? DateOfBirth { get; set; }
    public int? Age { get; set; }
    public string? BloodGroup { get; set; } // 'A+', 'B+', 'O+', 'AB+', etc.

    // Contact Information
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? PinCode { get; set; }

    // Emergency Contact
    public string? EmergencyContactName { get; set; }
    public string? EmergencyContactPhone { get; set; }
    public string? EmergencyContactRelation { get; set; }

    // Medical History (stored as JSON)
    public string? Allergies { get; set; } // JSONB: ['Penicillin', 'Peanuts']
    public string? ChronicConditions { get; set; } // JSONB: ['Diabetes', 'Hypertension']
    public string? PastSurgeries { get; set; } // JSONB
    public string? FamilyHistory { get; set; } // JSONB

    // Statistics
    public int TotalVisits { get; set; } = 0;
    public DateTime? LastVisitDate { get; set; }

    // Status
    public string Status { get; set; } = "Active"; // 'Active', 'Inactive'

    // Navigation Properties
    public Tenant Tenant { get; set; } = null!;
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    public ICollection<Consultation> Consultations { get; set; } = new List<Consultation>();
    public ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();
    public ICollection<InvoiceHeader> Invoices { get; set; } = new List<InvoiceHeader>();
}
