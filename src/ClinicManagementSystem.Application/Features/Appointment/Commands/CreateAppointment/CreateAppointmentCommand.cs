using ClinicManagementSystem.Application.Common;
using MediatR;
using ClinicManagementSystem.Application.DTOs.Appointment;

namespace ClinicManagementSystem.Application.Features.Appointment.Commands.CreateAppointment;

public class CreateAppointmentCommand : IRequest<Result<AppointmentResponse>>
{
    public Guid PatientId { get; set; }
    public Guid DoctorId { get; set; }
    public DateTime AppointmentDate { get; set; }
    public string TimeSlot { get; set; } = string.Empty;
    public string? Reason { get; set; }
    public string? Notes { get; set; }
}
