namespace ClinicManagementSystem.Application.DTOs.Doctor;

public class AvailableSlotResponse
{
    public string StartTime { get; set; } = string.Empty;
    public string EndTime { get; set; } = string.Empty;
    public bool IsAvailable { get; set; }
}

public class DoctorAvailableSlotsResponse
{
    public Guid DoctorId { get; set; }
    public string DoctorName { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public List<AvailableSlotResponse> Slots { get; set; } = new();
}
