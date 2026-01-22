using ClinicManagementSystem.Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ClinicManagementSystem.Application.DTOs.Appointment;
using ClinicManagementSystem.Application.Common.Interfaces;

namespace ClinicManagementSystem.Application.Features.Appointment.Queries.GetTodayAppointments;

public class GetTodayAppointmentsQueryHandler : IRequestHandler<GetTodayAppointmentsQuery, Result<TodayAppointmentsResponse>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetTodayAppointmentsQueryHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<TodayAppointmentsResponse>> Handle(GetTodayAppointmentsQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var tenantId = _currentUserService.TenantId;
            var targetDate = request.Date?.Date ?? DateTime.UtcNow.Date;

            var query = _context.Appointments
                .Where(a => a.TenantId == tenantId && a.AppointmentDate.Date == targetDate);

            if (request.DoctorId.HasValue)
                query = query.Where(a => a.DoctorId == request.DoctorId);

            var appointments = await query
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .AsNoTracking()
                .OrderBy(a => a.SlotStartTime)
                .Select(a => new AppointmentDetailResponse
                {
                    AppointmentId = a.AppointmentId,
                    AppointmentNumber = a.AppointmentNumber,
                    PatientId = a.PatientId,
                    PatientName = $"{a.Patient!.FirstName} {a.Patient!.LastName}".Trim(),
                    PatientPhone = a.Patient.PhoneNumber,
                    DoctorId = a.DoctorId,
                    DoctorName = $"{a.Doctor!.FirstName} {a.Doctor!.LastName}".Trim(),
                    AppointmentDate = a.AppointmentDate,
                    SlotStartTime = a.SlotStartTime.ToString(@"hh\:mm"),
                    SlotEndTime = a.SlotEndTime.ToString(@"hh\:mm"),
                    Status = a.Status,
                    AppointmentType = a.AppointmentType,
                    VisitType = a.VisitType ?? "FirstVisit",
                    ChiefComplaint = a.ChiefComplaint
                })
                .ToListAsync(cancellationToken);

            var response = new TodayAppointmentsResponse
            {
                Date = targetDate.ToString("yyyy-MM-dd"),
                TotalAppointments = appointments.Count,
                Booked = appointments.Count(a => a.Status == "Booked"),
                CheckedIn = appointments.Count(a => a.Status == "CheckedIn"),
                Completed = appointments.Count(a => a.Status == "Completed"),
                Cancelled = appointments.Count(a => a.Status == "Cancelled"),
                NoShow = appointments.Count(a => a.Status == "NoShow"),
                Appointments = appointments
            };

            return Result<TodayAppointmentsResponse>.Success(response);
        }
        catch (Exception ex)
        {
            return Result<TodayAppointmentsResponse>.Failure($"Error fetching today's appointments: {ex.Message}");
        }
    }
}
