using ClinicManagementSystem.Domain.Common;

namespace ClinicManagementSystem.Domain.Entities;

/// <summary>
/// Represents a prescription issued to a patient
/// </summary>
public class Prescription : BaseEntity, ITenantEntity
{
    public Guid PrescriptionId { get; set; }
    public Guid TenantId { get; set; }

    public string PrescriptionNumber { get; set; } = string.Empty; // RX-20260107-001

    public Guid ConsultationId { get; set; }
    public Guid PatientId { get; set; }
    public Guid DoctorId { get; set; }

    public DateTime PrescriptionDate { get; set; }

    // Additional Instructions
    public string? GeneralInstructions { get; set; }
    public string? DietaryAdvice { get; set; }

    // Status
    public string Status { get; set; } = "Active"; // 'Active', 'Dispensed', 'Cancelled'

    // Navigation Properties
    public Tenant Tenant { get; set; } = null!;
    public Consultation Consultation { get; set; } = null!;
    public Patient Patient { get; set; } = null!;
    public Doctor Doctor { get; set; } = null!;
    public ICollection<PrescriptionDetail> PrescriptionDetails { get; set; } = new List<PrescriptionDetail>();
}
