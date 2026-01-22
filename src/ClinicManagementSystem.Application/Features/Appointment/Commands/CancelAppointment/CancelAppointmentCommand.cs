using ClinicManagementSystem.Application.Common;
using MediatR;
using ClinicManagementSystem.Application.DTOs.Appointment;

namespace ClinicManagementSystem.Application.Features.Appointment.Commands.CancelAppointment;

public class CancelAppointmentCommand : IRequest<Result<AppointmentResponse>>
{
    public Guid AppointmentId { get; set; }
    public string? CancellationReason { get; set; }
}
