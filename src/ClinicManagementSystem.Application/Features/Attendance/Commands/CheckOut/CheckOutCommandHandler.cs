using ClinicManagementSystem.Application.Common;
using MediatR;
using ClinicManagementSystem.Application.DTOs.Attendance;
using ClinicManagementSystem.Application.Common.Interfaces;
using AutoMapper;

namespace ClinicManagementSystem.Application.Features.Attendance.Commands.CheckOut;

public class CheckOutCommandHandler : IRequestHandler<CheckOutCommand, Result<AttendanceResponse>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public CheckOutCommandHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result<AttendanceResponse>> Handle(CheckOutCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var attendance = await _context.StaffAttendances.FindAsync(new object[] { request.AttendanceId }, cancellationToken: cancellationToken);
            if (attendance == null)
                return Result<AttendanceResponse>.Failure("Attendance record not found");

            if (attendance.CheckOutTime.HasValue)
                return Result<AttendanceResponse>.Failure("Already checked out");

            attendance.CheckOutTime = DateTime.UtcNow;
            attendance.CheckOutMethod = "Manual";
            attendance.Notes = request.Notes;
            attendance.UpdatedAt = DateTime.UtcNow;

            _context.StaffAttendances.Update(attendance);
            await _context.SaveChangesAsync(cancellationToken);

            var response = _mapper.Map<AttendanceResponse>(attendance);
            return Result<AttendanceResponse>.Success(response);
        }
        catch (Exception ex)
        {
            return Result<AttendanceResponse>.Failure($"Error checking out: {ex.Message}");
        }
    }
}
