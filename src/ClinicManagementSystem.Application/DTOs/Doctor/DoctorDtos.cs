namespace ClinicManagementSystem.Application.DTOs.Doctor;

public class CreateDoctorRequest
{
    public Guid UserId { get; set; }
    public string Specialization { get; set; } = string.Empty;
    public string? Qualification { get; set; }
    public string? RegistrationNumber { get; set; }
    public int Experience { get; set; }
    public decimal ConsultationFee { get; set; }
    public decimal? FollowUpFee { get; set; }
    public int ConsultationDuration { get; set; } = 15; // in minutes
}

public class CreateDoctorScheduleRequest
{
    public int DayOfWeek { get; set; } // 0-6 (Sunday-Saturday)
    public string StartTime { get; set; } = string.Empty; // HH:mm
    public string EndTime { get; set; } = string.Empty; // HH:mm
    public int SlotDuration { get; set; } = 15; // in minutes
    public int MaxPatientsPerSlot { get; set; } = 1;
    public DateTime? EffectiveFrom { get; set; }
}

public class CreateDoctorLeaveRequest
{
    public string LeaveDate { get; set; } = string.Empty; // YYYY-MM-DD
    public string LeaveType { get; set; } = "FullDay"; // FullDay, HalfDay
    public string? Reason { get; set; }
}
