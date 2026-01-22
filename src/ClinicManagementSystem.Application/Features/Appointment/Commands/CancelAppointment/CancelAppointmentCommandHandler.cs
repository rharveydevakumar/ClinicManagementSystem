using ClinicManagementSystem.Application.Common;
using MediatR;
using ClinicManagementSystem.Application.DTOs.Appointment;
using ClinicManagementSystem.Application.Common.Interfaces;
using AutoMapper;

namespace ClinicManagementSystem.Application.Features.Appointment.Commands.CancelAppointment;

public class CancelAppointmentCommandHandler : IRequestHandler<CancelAppointmentCommand, Result<AppointmentResponse>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public CancelAppointmentCommandHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result<AppointmentResponse>> Handle(CancelAppointmentCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var appointment = await _context.Appointments.FindAsync(new object[] { request.AppointmentId }, cancellationToken: cancellationToken);
            if (appointment == null)
                return Result<AppointmentResponse>.Failure("Appointment not found");

            if (appointment.Status == "Cancelled")
                return Result<AppointmentResponse>.Failure("Appointment is already cancelled");

            appointment.Status = "Cancelled";
            appointment.Notes = request.CancellationReason ?? appointment.Notes;
            appointment.UpdatedAt = DateTime.UtcNow;

            _context.Appointments.Update(appointment);
            await _context.SaveChangesAsync(cancellationToken);

            var response = _mapper.Map<AppointmentResponse>(appointment);
            return Result<AppointmentResponse>.Success(response);
        }
        catch (Exception ex)
        {
            return Result<AppointmentResponse>.Failure($"Error cancelling appointment: {ex.Message}");
        }
    }
}
