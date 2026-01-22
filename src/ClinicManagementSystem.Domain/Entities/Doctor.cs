using ClinicManagementSystem.Domain.Common;

namespace ClinicManagementSystem.Domain.Entities;

/// <summary>
/// Represents a doctor with extended professional information
/// </summary>
public class Doctor : BaseEntity, ITenantEntity
{
    public Guid DoctorId { get; set; }
    public Guid TenantId { get; set; }
    public Guid UserId { get; set; }

    // Professional Information
    public string? Specialization { get; set; } // 'Cardiology', 'Dermatology', etc.
    public string? Qualification { get; set; } // 'MBBS, MD'
    public string? RegistrationNumber { get; set; } // Medical council registration
    public int? Experience { get; set; } // Years of experience

    // Consultation Fees
    public decimal ConsultationFee { get; set; } = 0;
    public decimal FollowUpFee { get; set; } = 0;
    public int ConsultationDuration { get; set; } = 15; // Minutes

    // Availability
    public bool IsAvailableForAppointments { get; set; } = true;

    // Statistics
    public int TotalConsultations { get; set; } = 0;
    public decimal? AverageRating { get; set; }

    // Status
    public bool IsActive { get; set; } = true;

    // Navigation Properties
    public Tenant Tenant { get; set; } = null!;
    public User User { get; set; } = null!;
    public ICollection<DoctorSchedule> Schedules { get; set; } = new List<DoctorSchedule>();
    public ICollection<DoctorLeave> Leaves { get; set; } = new List<DoctorLeave>();
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    public ICollection<Consultation> Consultations { get; set; } = new List<Consultation>();
}
