using ClinicManagementSystem.Application.Common;
using MediatR;
using ClinicManagementSystem.Application.DTOs.Attendance;

namespace ClinicManagementSystem.Application.Features.Attendance.Queries.GetAttendanceSummary;

public class GetAttendanceSummaryQuery : IRequest<Result<AttendanceSummaryDto>>
{
    public Guid UserId { get; set; }
    public int Month { get; set; }
    public int Year { get; set; }
}
