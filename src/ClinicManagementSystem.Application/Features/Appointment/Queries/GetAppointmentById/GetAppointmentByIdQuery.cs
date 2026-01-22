using ClinicManagementSystem.Application.Common;
using MediatR;
using ClinicManagementSystem.Application.DTOs.Appointment;

namespace ClinicManagementSystem.Application.Features.Appointment.Queries.GetAppointmentById;

public class GetAppointmentByIdQuery : IRequest<Result<AppointmentDetailResponse>>
{
    public Guid AppointmentId { get; set; }
}
