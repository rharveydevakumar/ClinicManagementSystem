using ClinicManagementSystem.Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ClinicManagementSystem.Application.DTOs.Attendance;
using ClinicManagementSystem.Application.Common.Interfaces;

namespace ClinicManagementSystem.Application.Features.Attendance.Queries.GetAttendanceSummary;

public class GetAttendanceSummaryQueryHandler : IRequestHandler<GetAttendanceSummaryQuery, Result<AttendanceSummaryDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAttendanceSummaryQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<AttendanceSummaryDto>> Handle(GetAttendanceSummaryQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var startDate = new DateTime(request.Year, request.Month, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);

            var records = await _context.StaffAttendances
                .Where(a => a.UserId == request.UserId && 
                            a.AttendanceDate >= startDate && 
                            a.AttendanceDate <= endDate)
                .ToListAsync(cancellationToken);

            var totalDays = endDate.Day;
            var presentDays = records.Count(r => r.Status == "Present");
            var absentDays = records.Count(r => r.Status == "Absent");
            var leaveDays = records.Count(r => r.Status == "Leave");
            var halfDays = records.Count(r => r.Status == "HalfDay");
            var totalHours = records.Sum(r => r.TotalHours ?? 0);

            var summary = new AttendanceSummaryDto
            {
                TotalDays = totalDays,
                PresentDays = presentDays,
                AbsentDays = absentDays,
                LeaveDays = leaveDays,
                HalfDays = halfDays,
                TotalHours = totalHours
            };

            return Result<AttendanceSummaryDto>.Success(summary);
        }
        catch (Exception ex)
        {
            return Result<AttendanceSummaryDto>.Failure($"Error fetching attendance summary: {ex.Message}");
        }
    }
}
