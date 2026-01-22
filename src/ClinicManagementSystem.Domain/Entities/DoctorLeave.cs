using ClinicManagementSystem.Domain.Common;

namespace ClinicManagementSystem.Domain.Entities;

/// <summary>
/// Represents a doctor's leave/unavailability
/// </summary>
public class DoctorLeave : ITenantEntity
{
    public Guid LeaveId { get; set; }
    public Guid TenantId { get; set; }
    public Guid DoctorId { get; set; }

    public DateTime LeaveDate { get; set; }
    public TimeSpan? StartTime { get; set; }
    public TimeSpan? EndTime { get; set; }
    public string? Reason { get; set; }
    public string? LeaveType { get; set; } // 'FullDay', 'PartialDay', 'Emergency'

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Guid? CreatedBy { get; set; }

    // Navigation Properties
    public Tenant Tenant { get; set; } = null!;
    public Doctor Doctor { get; set; } = null!;
}
