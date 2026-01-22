using ClinicManagementSystem.Application.Common;
using ClinicManagementSystem.Application.Common.Interfaces;
using ClinicManagementSystem.Application.DTOs.Doctor;
using ClinicManagementSystem.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagementSystem.Application.Features.Doctor.Commands.CreateDoctor;

public class CreateDoctorCommandHandler : IRequestHandler<CreateDoctorCommand, Result<DoctorResponse>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public CreateDoctorCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<DoctorResponse>> Handle(CreateDoctorCommand request, CancellationToken cancellationToken)
    {
        // Verify user exists and belongs to same tenant
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.UserId == request.UserId && u.TenantId == _currentUserService.TenantId, cancellationToken);

        if (user == null)
        {
            return Result<DoctorResponse>.Failure("User not found");
        }

        // Check if doctor profile already exists for this user
        var existingDoctor = await _context.Doctors
            .FirstOrDefaultAsync(d => d.UserId == request.UserId, cancellationToken);

        if (existingDoctor != null)
        {
            return Result<DoctorResponse>.Failure("Doctor profile already exists for this user");
        }

        var doctor = new Domain.Entities.Doctor
        {
            DoctorId = Guid.NewGuid(),
            TenantId = _currentUserService.TenantId ?? throw new InvalidOperationException("TenantId is required"),
            UserId = request.UserId,
            Specialization = request.Specialization,
            Qualification = request.Qualification,
            RegistrationNumber = request.RegistrationNumber,
            Experience = request.Experience,
            ConsultationFee = request.ConsultationFee,
            FollowUpFee = request.FollowUpFee,
            ConsultationDuration = request.ConsultationDuration,
            IsAvailableForAppointments = true,
            TotalConsultations = 0,
            IsActive = true
        };

        _context.Doctors.Add(doctor);
        await _context.SaveChangesAsync(cancellationToken);

        var response = new DoctorResponse
        {
            DoctorId = doctor.DoctorId,
            UserId = doctor.UserId,
            FullName = $"{user.FirstName} {user.LastName}".Trim(),
            Specialization = doctor.Specialization,
            Qualification = doctor.Qualification,
            Experience = doctor.Experience,
            ConsultationFee = doctor.ConsultationFee,
            FollowUpFee = doctor.FollowUpFee,
            ConsultationDuration = doctor.ConsultationDuration,
            IsAvailableForAppointments = doctor.IsAvailableForAppointments,
            TotalConsultations = doctor.TotalConsultations,
            AverageRating = doctor.AverageRating,
            IsActive = doctor.IsActive
        };

        return Result<DoctorResponse>.Success(response, "Doctor profile created successfully");
    }
}
