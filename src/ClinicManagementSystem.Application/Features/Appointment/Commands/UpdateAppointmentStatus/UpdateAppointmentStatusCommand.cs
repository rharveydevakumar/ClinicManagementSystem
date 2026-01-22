using ClinicManagementSystem.Application.Common;
using MediatR;
using ClinicManagementSystem.Application.DTOs.Appointment;

namespace ClinicManagementSystem.Application.Features.Appointment.Commands.UpdateAppointmentStatus;

public class UpdateAppointmentStatusCommand : IRequest<Result<AppointmentResponse>>
{
    public Guid AppointmentId { get; set; }
    public string Status { get; set; } = string.Empty; // Scheduled, Completed, Cancelled, NoShow
}
