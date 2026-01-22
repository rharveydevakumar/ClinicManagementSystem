namespace ClinicManagementSystem.Application.DTOs.Attendance;

public class CheckInRequest
{
    public Guid UserId { get; set; }
    public string? BiometricDeviceId { get; set; }
    public string CheckInMethod { get; set; } = "Fingerprint"; // Fingerprint, Card, Manual
}

public class CheckOutRequest
{
    public Guid UserId { get; set; }
    public string? BiometricDeviceId { get; set; }
    public string CheckOutMethod { get; set; } = "Fingerprint";
}

public class AttendanceResponse
{
    public Guid AttendanceId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public DateTime AttendanceDate { get; set; }
    public DateTime? CheckInTime { get; set; }
    public DateTime? CheckOutTime { get; set; }
    public decimal? TotalHours { get; set; }
    public string Status { get; set; } = "Present"; // Present, Absent, Leave, HalfDay
}

public class AttendanceReportResponse
{
    public Guid UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public AttendancePeriodDto Period { get; set; } = new();
    public AttendanceSummaryDto Summary { get; set; } = new();
    public List<AttendanceDetailDto> Records { get; set; } = new();
}

public class AttendancePeriodDto
{
    public DateTime From { get; set; }
    public DateTime To { get; set; }
}

public class AttendanceSummaryDto
{
    public int TotalDays { get; set; }
    public int PresentDays { get; set; }
    public int AbsentDays { get; set; }
    public int LeaveDays { get; set; }
    public int HalfDays { get; set; }
    public decimal TotalHours { get; set; }
}

public class AttendanceDetailDto
{
    public DateTime AttendanceDate { get; set; }
    public string? CheckInTime { get; set; }
    public string? CheckOutTime { get; set; }
    public decimal? TotalHours { get; set; }
    public string Status { get; set; } = string.Empty;
}
