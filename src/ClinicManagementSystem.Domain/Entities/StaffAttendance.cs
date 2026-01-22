using ClinicManagementSystem.Domain.Common;

namespace ClinicManagementSystem.Domain.Entities;

/// <summary>
/// Represents staff attendance tracking (biometric integration)
/// </summary>
public class StaffAttendance : BaseEntity, ITenantEntity
{
    public Guid AttendanceId { get; set; }
    public Guid TenantId { get; set; }
    public Guid UserId { get; set; }

    public DateTime AttendanceDate { get; set; }
    public DateTime? CheckInTime { get; set; }
    public DateTime? CheckOutTime { get; set; }

    // Biometric Data
    public string? BiometricDeviceId { get; set; }
    public string? CheckInMethod { get; set; } // 'Fingerprint', 'FaceRecognition', 'Manual'
    public string? CheckOutMethod { get; set; }

    // Calculated Fields
    public decimal? TotalHours { get; set; }
    public string? Status { get; set; } // 'Present', 'Absent', 'HalfDay', 'Leave'

    public string? Notes { get; set; }

    // Navigation Properties
    public Tenant Tenant { get; set; } = null!;
    public User User { get; set; } = null!;
}
