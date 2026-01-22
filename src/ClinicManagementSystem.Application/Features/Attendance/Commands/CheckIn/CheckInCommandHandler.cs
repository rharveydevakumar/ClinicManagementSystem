using ClinicManagementSystem.Application.Common;
using MediatR;
using ClinicManagementSystem.Application.DTOs.Attendance;
using ClinicManagementSystem.Application.Common.Interfaces;
using AutoMapper;

namespace ClinicManagementSystem.Application.Features.Attendance.Commands.CheckIn;

public class CheckInCommandHandler : IRequestHandler<CheckInCommand, Result<AttendanceResponse>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public CheckInCommandHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result<AttendanceResponse>> Handle(CheckInCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var user = await _context.Users.FindAsync(new object[] { request.StaffId }, cancellationToken: cancellationToken);
            if (user == null)
                return Result<AttendanceResponse>.Failure("Staff not found");

            var attendance = new Domain.Entities.StaffAttendance
            {
                AttendanceId = Guid.NewGuid(),
                UserId = request.StaffId,
                AttendanceDate = DateTime.UtcNow.Date,
                CheckInTime = DateTime.UtcNow,
                CheckInMethod = request.BiometricId,
                BiometricDeviceId = request.BiometricId,
                Status = "Present",
                TenantId = user.TenantId,
                CreatedAt = DateTime.UtcNow,
            };

            _context.StaffAttendances.Add(attendance);
            await _context.SaveChangesAsync(cancellationToken);

            var response = _mapper.Map<AttendanceResponse>(attendance);
            return Result<AttendanceResponse>.Success(response);
        }
        catch (Exception ex)
        {
            return Result<AttendanceResponse>.Failure($"Error checking in: {ex.Message}");
        }
    }
}
