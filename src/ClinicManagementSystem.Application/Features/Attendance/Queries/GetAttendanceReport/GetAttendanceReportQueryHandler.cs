using ClinicManagementSystem.Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ClinicManagementSystem.Application.DTOs.Attendance;
using ClinicManagementSystem.Application.Common.Interfaces;
using AutoMapper;

namespace ClinicManagementSystem.Application.Features.Attendance.Queries.GetAttendanceReport;

public class GetAttendanceReportQueryHandler : IRequestHandler<GetAttendanceReportQuery, Result<List<AttendanceReportResponse>>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetAttendanceReportQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result<List<AttendanceReportResponse>>> Handle(GetAttendanceReportQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var query = _context.StaffAttendances
                .Include(a => a.User)
                .Where(a => a.AttendanceDate >= request.StartDate && a.AttendanceDate <= request.EndDate);

            if (request.UserId.HasValue)
                query = query.Where(a => a.UserId == request.UserId);

            var records = await query.OrderByDescending(a => a.AttendanceDate).ToListAsync(cancellationToken);

            var response = _mapper.Map<List<AttendanceReportResponse>>(records);
            return Result<List<AttendanceReportResponse>>.Success(response);
        }
        catch (Exception ex)
        {
            return Result<List<AttendanceReportResponse>>.Failure($"Error fetching attendance report: {ex.Message}");
        }
    }
}
