using ClinicManagementSystem.Application.Common;
using ClinicManagementSystem.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagementSystem.Application.Features.Appointment.Queries.GetDoctorAppointments;

public class GetDoctorAppointmentsQueryHandler : IRequestHandler<GetDoctorAppointmentsQuery, Result<List<DoctorAppointmentResponse>>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetDoctorAppointmentsQueryHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<List<DoctorAppointmentResponse>>> Handle(GetDoctorAppointmentsQuery request, CancellationToken cancellationToken)
    {
        var tenantId = _currentUserService.TenantId;
        var fromDate = request.FromDate ?? DateTime.UtcNow.Date.AddDays(-30);
        var toDate = request.ToDate ?? DateTime.UtcNow.Date.AddDays(30);

        var appointments = await _context.Appointments
            .Where(a => a.TenantId == tenantId && 
                        a.DoctorId == request.DoctorId &&
                        a.AppointmentDate >= fromDate &&
                        a.AppointmentDate <= toDate)
            .Include(a => a.Patient)
            .AsNoTracking()
            .OrderBy(a => a.AppointmentDate)
            .ThenBy(a => a.SlotStartTime)
            .Select(a => new DoctorAppointmentResponse
            {
                AppointmentId = a.AppointmentId,
                AppointmentNumber = a.AppointmentNumber,
                PatientId = a.PatientId,
                PatientName = $"{a.Patient!.FirstName} {a.Patient!.LastName}".Trim(),
                AppointmentDate = a.AppointmentDate,
                SlotStartTime = a.SlotStartTime,
                SlotEndTime = a.SlotEndTime,
                Status = a.Status,
                AppointmentType = a.AppointmentType,
                ChiefComplaint = a.ChiefComplaint,
                CheckInTime = a.CheckInTime,
                ConsultationStartTime = a.ConsultationStartTime,
                ConsultationEndTime = a.ConsultationEndTime
            })
            .ToListAsync(cancellationToken);

        return Result<List<DoctorAppointmentResponse>>.Success(appointments);
    }
}
