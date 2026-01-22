using ClinicManagementSystem.Domain.Common;

namespace ClinicManagementSystem.Domain.Entities;

/// <summary>
/// Represents a doctor's weekly schedule template
/// </summary>
public class DoctorSchedule : ITenantEntity
{
    public Guid ScheduleId { get; set; }
    public Guid TenantId { get; set; }
    public Guid DoctorId { get; set; }

    public int DayOfWeek { get; set; } // 0=Sunday, 1=Monday, ..., 6=Saturday
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public int SlotDuration { get; set; } = 15; // Minutes
    public int MaxPatientsPerSlot { get; set; } = 1;

    public bool IsActive { get; set; } = true;
    public DateTime? EffectiveFrom { get; set; }
    public DateTime? EffectiveTo { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation Properties
    public Tenant Tenant { get; set; } = null!;
    public Doctor Doctor { get; set; } = null!;
}
