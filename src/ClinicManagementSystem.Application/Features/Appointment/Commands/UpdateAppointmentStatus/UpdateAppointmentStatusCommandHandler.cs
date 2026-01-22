using ClinicManagementSystem.Application.Common;
using MediatR;
using ClinicManagementSystem.Application.DTOs.Appointment;
using ClinicManagementSystem.Application.Common.Interfaces;
using AutoMapper;

namespace ClinicManagementSystem.Application.Features.Appointment.Commands.UpdateAppointmentStatus;

public class UpdateAppointmentStatusCommandHandler : IRequestHandler<UpdateAppointmentStatusCommand, Result<AppointmentResponse>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public UpdateAppointmentStatusCommandHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result<AppointmentResponse>> Handle(UpdateAppointmentStatusCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var appointment = await _context.Appointments.FindAsync(new object[] { request.AppointmentId }, cancellationToken: cancellationToken);
            if (appointment == null)
                return Result<AppointmentResponse>.Failure("Appointment not found");

            appointment.Status = request.Status;
            appointment.UpdatedAt = DateTime.UtcNow;

            _context.Appointments.Update(appointment);
            await _context.SaveChangesAsync(cancellationToken);

            var response = _mapper.Map<AppointmentResponse>(appointment);
            return Result<AppointmentResponse>.Success(response);
        }
        catch (Exception ex)
        {
            return Result<AppointmentResponse>.Failure($"Error updating appointment status: {ex.Message}");
        }
    }
}
