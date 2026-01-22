namespace ClinicManagementSystem.Application.DTOs.Appointment;

public class CreateAppointmentRequest
{
    public Guid PatientId { get; set; }
    public Guid DoctorId { get; set; }
    public string AppointmentDate { get; set; } = string.Empty; // YYYY-MM-DD
    public string SlotStartTime { get; set; } = string.Empty; // HH:mm
    public string SlotEndTime { get; set; } = string.Empty; // HH:mm
    public string AppointmentType { get; set; } = "Regular"; // Regular, WalkIn
    public string VisitType { get; set; } = "FirstVisit"; // FirstVisit, FollowUp
    public string? ChiefComplaint { get; set; }
}

public class UpdateAppointmentStatusRequest
{
    public string Status { get; set; } = string.Empty; // Booked, CheckedIn, Completed, Cancelled, NoShow
}

public class CancelAppointmentRequest
{
    public string? CancellationReason { get; set; }
}

public class AppointmentResponse
{
    public Guid AppointmentId { get; set; }
    public string AppointmentNumber { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public string DoctorName { get; set; } = string.Empty;
    public DateTime AppointmentDate { get; set; }
    public string SlotStartTime { get; set; } = string.Empty;
    public string SlotEndTime { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? ChiefComplaint { get; set; }
}

public class AppointmentDetailResponse : AppointmentResponse
{
    public Guid PatientId { get; set; }
    public string? PatientPhone { get; set; }
    public Guid DoctorId { get; set; }
    public string AppointmentType { get; set; } = string.Empty;
    public string VisitType { get; set; } = string.Empty;
}

public class TodayAppointmentsResponse
{
    public string Date { get; set; } = string.Empty;
    public int TotalAppointments { get; set; }
    public int Booked { get; set; }
    public int CheckedIn { get; set; }
    public int Completed { get; set; }
    public int Cancelled { get; set; }
    public int NoShow { get; set; }
    public List<AppointmentDetailResponse> Appointments { get; set; } = new();
}
