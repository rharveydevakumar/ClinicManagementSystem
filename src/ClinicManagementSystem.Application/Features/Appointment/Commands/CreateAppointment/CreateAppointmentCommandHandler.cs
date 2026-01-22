using ClinicManagementSystem.Application.Common;
using MediatR;
using ClinicManagementSystem.Domain.Entities;
using ClinicManagementSystem.Application.DTOs.Appointment;
using ClinicManagementSystem.Application.Common.Interfaces;
using AutoMapper;

namespace ClinicManagementSystem.Application.Features.Appointment.Commands.CreateAppointment;

public class CreateAppointmentCommandHandler : IRequestHandler<CreateAppointmentCommand, Result<AppointmentResponse>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public CreateAppointmentCommandHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result<AppointmentResponse>> Handle(CreateAppointmentCommand request, CancellationToken cancellationToken)
    {
        try
        {
            // Create a new appointment with simplified data
            var appointment = new Domain.Entities.Appointment
            {
                AppointmentId = Guid.NewGuid(),
                PatientId = request.PatientId,
                DoctorId = request.DoctorId,
                AppointmentDate = request.AppointmentDate,
                Status = "Booked",
                TenantId = Guid.NewGuid(), // Will be set by the service layer
            };

            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync(cancellationToken);

            var response = _mapper.Map<AppointmentResponse>(appointment);
            return Result<AppointmentResponse>.Success(response);
        }
        catch (Exception ex)
        {
            return Result<AppointmentResponse>.Failure($"Error creating appointment: {ex.Message}");
        }
    }
}
