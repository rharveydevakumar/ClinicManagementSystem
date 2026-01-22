namespace ClinicManagementSystem.Application.DTOs.Doctor;

public class DoctorResponse
{
    public Guid DoctorId { get; set; }
    public Guid UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? Specialization { get; set; }
    public string? Qualification { get; set; }
    public int? Experience { get; set; }
    public decimal ConsultationFee { get; set; }
    public decimal FollowUpFee { get; set; }
    public int ConsultationDuration { get; set; }
    public bool IsAvailableForAppointments { get; set; }
    public int TotalConsultations { get; set; }
    public decimal? AverageRating { get; set; }
    public bool IsActive { get; set; }
}

public class DoctorScheduleResponse
{
    public Guid ScheduleId { get; set; }
    public int DayOfWeek { get; set; }
    public string DayName { get; set; } = string.Empty;
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public int SlotDuration { get; set; }
    public int MaxPatientsPerSlot { get; set; }
    public bool IsActive { get; set; }
}
