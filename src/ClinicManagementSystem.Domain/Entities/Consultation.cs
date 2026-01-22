using ClinicManagementSystem.Domain.Common;

namespace ClinicManagementSystem.Domain.Entities;

/// <summary>
/// Represents a consultation/visit record (Electronic Medical Record)
/// </summary>
public class Consultation : BaseEntity, ITenantEntity
{
    public Guid ConsultationId { get; set; }
    public Guid TenantId { get; set; }

    public Guid? AppointmentId { get; set; }
    public Guid PatientId { get; set; }
    public Guid DoctorId { get; set; }

    public DateTime ConsultationDate { get; set; }
    public DateTime ConsultationTime { get; set; } = DateTime.UtcNow;

    // Clinical Data
    public string? ChiefComplaint { get; set; }
    public string? HistoryOfPresentIllness { get; set; }

    // Vitals (stored as JSON)
    public string? Vitals { get; set; } // JSONB: {"bp": "120/80", "pulse": 72, "temperature": 98.6, "weight": 70, "height": 170, "spo2": 98}

    // Examination
    public string? PhysicalExamination { get; set; }

    // Diagnosis
    public string? ProvisionalDiagnosis { get; set; }
    public string? FinalDiagnosis { get; set; }
    public string? DiagnosisCodes { get; set; } // JSONB: ICD-10 codes

    // Treatment
    public string? TreatmentPlan { get; set; }
    public string? ClinicalNotes { get; set; }

    // Follow-up
    public bool FollowUpRequired { get; set; } = false;
    public DateTime? FollowUpDate { get; set; }
    public string? FollowUpInstructions { get; set; }

    // Attachments
    public string? Attachments { get; set; } // JSONB: [{"fileName": "report.pdf", "url": "s3://...", "type": "LabReport"}]

    // Status
    public string Status { get; set; } = "Completed"; // 'InProgress', 'Completed'

    // Navigation Properties
    public Tenant Tenant { get; set; } = null!;
    public Patient Patient { get; set; } = null!;
    public Doctor Doctor { get; set; } = null!;
    public Appointment? Appointment { get; set; }
    public ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();
}
