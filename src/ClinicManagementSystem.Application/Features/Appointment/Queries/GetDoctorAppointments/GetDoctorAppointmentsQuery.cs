using ClinicManagementSystem.Application.Common;
using MediatR;

namespace ClinicManagementSystem.Application.Features.Appointment.Queries.GetDoctorAppointments;

public class GetDoctorAppointmentsQuery : IRequest<Result<List<DoctorAppointmentResponse>>>
{
    public Guid DoctorId { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}

public class DoctorAppointmentResponse
{
    public Guid AppointmentId { get; set; }
    public string AppointmentNumber { get; set; } = string.Empty;
    public Guid PatientId { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public DateTime AppointmentDate { get; set; }
    public TimeSpan SlotStartTime { get; set; }
    public TimeSpan SlotEndTime { get; set; }
    public string Status { get; set; } = string.Empty;
    public string AppointmentType { get; set; } = string.Empty;
    public string? ChiefComplaint { get; set; }
    public DateTime? CheckInTime { get; set; }
    public DateTime? ConsultationStartTime { get; set; }
    public DateTime? ConsultationEndTime { get; set; }
}
