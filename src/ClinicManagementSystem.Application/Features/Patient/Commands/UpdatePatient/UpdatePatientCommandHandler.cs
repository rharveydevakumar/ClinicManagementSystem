using ClinicManagementSystem.Application.Common;
using ClinicManagementSystem.Application.Common.Interfaces;
using ClinicManagementSystem.Application.DTOs.Patient;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagementSystem.Application.Features.Patient.Commands.UpdatePatient;

public class UpdatePatientCommandHandler : IRequestHandler<UpdatePatientCommand, Result<PatientResponse>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public UpdatePatientCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<PatientResponse>> Handle(UpdatePatientCommand request, CancellationToken cancellationToken)
    {
        var patient = await _context.Patients
            .FirstOrDefaultAsync(p => p.PatientId == request.PatientId && p.TenantId == _currentUserService.TenantId, cancellationToken);

        if (patient == null)
        {
            return Result<PatientResponse>.Failure("Patient not found");
        }

        if (!string.IsNullOrEmpty(request.Phone))
            patient.Phone = request.Phone;

        if (!string.IsNullOrEmpty(request.Email))
            patient.Email = request.Email;

        if (!string.IsNullOrEmpty(request.Address))
            patient.Address = request.Address;

        await _context.SaveChangesAsync(cancellationToken);

        var response = new PatientResponse
        {
            PatientId = patient.PatientId,
            PatientNumber = patient.PatientNumber,
            FullName = $"{patient.FirstName} {patient.LastName}".Trim(),
            Gender = patient.Gender,
            Age = patient.Age,
            Phone = patient.Phone,
            BloodGroup = patient.BloodGroup,
            TotalVisits = patient.TotalVisits,
            Status = patient.Status
        };

        return Result<PatientResponse>.Success(response, "Patient updated successfully");
    }
}
