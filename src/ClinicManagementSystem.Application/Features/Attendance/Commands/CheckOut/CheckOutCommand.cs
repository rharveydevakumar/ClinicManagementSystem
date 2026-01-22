using ClinicManagementSystem.Application.Common;
using MediatR;
using ClinicManagementSystem.Application.DTOs.Attendance;

namespace ClinicManagementSystem.Application.Features.Attendance.Commands.CheckOut;

public class CheckOutCommand : IRequest<Result<AttendanceResponse>>
{
    public Guid AttendanceId { get; set; }
    public string? CheckOutLocation { get; set; }
    public string? Notes { get; set; }
}
