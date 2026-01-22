using ClinicManagementSystem.Application.Common;
using MediatR;
using ClinicManagementSystem.Application.DTOs.Attendance;

namespace ClinicManagementSystem.Application.Features.Attendance.Commands.CheckIn;

public class CheckInCommand : IRequest<Result<AttendanceResponse>>
{
    public Guid StaffId { get; set; }
    public string? Location { get; set; }
    public string? BiometricId { get; set; }
}
