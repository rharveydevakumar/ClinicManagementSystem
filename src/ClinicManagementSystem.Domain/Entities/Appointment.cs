using ClinicManagementSystem.Domain.Common;

namespace ClinicManagementSystem.Domain.Entities;

/// <summary>
/// Represents a patient appointment with a doctor
/// </summary>
public class Appointment : BaseEntity, ITenantEntity
{
    public Guid AppointmentId { get; set; }
    public Guid TenantId { get; set; }

    public string AppointmentNumber { get; set; } = string.Empty; // APT-20260107-001

    public Guid PatientId { get; set; }
    public Guid DoctorId { get; set; }

    // Schedule
    public DateTime AppointmentDate { get; set; }
    public TimeSpan SlotStartTime { get; set; }
    public TimeSpan SlotEndTime { get; set; }

    // Type
    public string AppointmentType { get; set; } = "Regular"; // 'Regular', 'FollowUp', 'WalkIn', 'Emergency'
    public string? VisitType { get; set; } // 'FirstVisit', 'FollowUp'

    // Status
    public string Status { get; set; } = "Booked"; // 'Booked', 'CheckedIn', 'InConsultation', 'Completed', 'Cancelled', 'NoShow'

    // Timing
    public DateTime? CheckInTime { get; set; }
    public DateTime? ConsultationStartTime { get; set; }
    public DateTime? ConsultationEndTime { get; set; }

    // Details
    public string? ChiefComplaint { get; set; }
    public string? Notes { get; set; }
    public string? CancellationReason { get; set; }

    // Audit
    public DateTime? CancelledAt { get; set; }
    public Guid? CancelledBy { get; set; }

    // Navigation Properties
    public Tenant Tenant { get; set; } = null!;
    public Patient Patient { get; set; } = null!;
    public Doctor Doctor { get; set; } = null!;
    public Consultation? Consultation { get; set; }
}
