using ClinicManagementSystem.Application.Common;
using MediatR;
using ClinicManagementSystem.Application.DTOs.Attendance;

namespace ClinicManagementSystem.Application.Features.Attendance.Queries.GetAttendanceReport;

public class GetAttendanceReportQuery : IRequest<Result<List<AttendanceReportResponse>>>
{
    public Guid? UserId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
}
