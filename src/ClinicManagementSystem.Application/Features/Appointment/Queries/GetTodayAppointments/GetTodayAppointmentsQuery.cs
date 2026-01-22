using ClinicManagementSystem.Application.Common;
using MediatR;
using ClinicManagementSystem.Application.DTOs.Appointment;

namespace ClinicManagementSystem.Application.Features.Appointment.Queries.GetTodayAppointments;

public class GetTodayAppointmentsQuery : IRequest<Result<TodayAppointmentsResponse>>
{
    public Guid? DoctorId { get; set; }
    public DateTime? Date { get; set; }
}
