using ClinicManagementSystem.Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ClinicManagementSystem.Application.DTOs.Appointment;
using ClinicManagementSystem.Application.Common.Interfaces;

namespace ClinicManagementSystem.Application.Features.Appointment.Queries.GetAppointmentById;

public class GetAppointmentByIdQueryHandler : IRequestHandler<GetAppointmentByIdQuery, Result<AppointmentDetailResponse>>
{
    private readonly IApplicationDbContext _context;

    public GetAppointmentByIdQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<AppointmentDetailResponse>> Handle(GetAppointmentByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var appointment = await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .AsNoTracking()
                .Where(a => a.AppointmentId == request.AppointmentId)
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
                .FirstOrDefaultAsync(cancellationToken);

            if (appointment == null)
                return Result<AppointmentDetailResponse>.Failure("Appointment not found");

            return Result<AppointmentDetailResponse>.Success(appointment);
        }
        catch (Exception ex)
        {
            return Result<AppointmentDetailResponse>.Failure($"Error fetching appointment: {ex.Message}");
        }
    }
}
