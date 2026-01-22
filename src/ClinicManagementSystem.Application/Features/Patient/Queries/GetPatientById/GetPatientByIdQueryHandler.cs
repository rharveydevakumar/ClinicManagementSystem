using ClinicManagementSystem.Application.Common;
using ClinicManagementSystem.Application.Common.Interfaces;
using ClinicManagementSystem.Application.DTOs.Patient;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace ClinicManagementSystem.Application.Features.Patient.Queries.GetPatientById;

public class GetPatientByIdQueryHandler : IRequestHandler<GetPatientByIdQuery, Result<PatientDetailResponse>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetPatientByIdQueryHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<PatientDetailResponse>> Handle(GetPatientByIdQuery request, CancellationToken cancellationToken)
    {
        var patient = await _context.Patients
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.PatientId == request.PatientId && p.TenantId == _currentUserService.TenantId, cancellationToken);

        if (patient == null)
        {
            return Result<PatientDetailResponse>.Failure("Patient not found");
        }

        var allergies = !string.IsNullOrEmpty(patient.Allergies) 
            ? JsonSerializer.Deserialize<List<string>>(patient.Allergies) 
            : null;

        var chronicConditions = !string.IsNullOrEmpty(patient.ChronicConditions)
            ? JsonSerializer.Deserialize<List<string>>(patient.ChronicConditions)
            : null;

        var response = new PatientDetailResponse
        {
            PatientId = patient.PatientId,
            PatientNumber = patient.PatientNumber,
            FullName = $"{patient.FirstName} {patient.LastName}".Trim(),
            Gender = patient.Gender,
            Age = patient.Age,
            Phone = patient.Phone,
            BloodGroup = patient.BloodGroup,
            TotalVisits = patient.TotalVisits,
            LastVisitDate = patient.LastVisitDate,
            Status = patient.Status,
            Email = patient.Email,
            Address = patient.Address,
            City = patient.City,
            State = patient.State,
            PinCode = patient.PinCode,
            EmergencyContact = new EmergencyContactDto
            {
                Name = patient.EmergencyContactName ?? "",
                Phone = patient.EmergencyContactPhone ?? "",
                Relation = patient.EmergencyContactRelation ?? ""
            },
            Allergies = allergies,
            ChronicConditions = chronicConditions
        };

        return Result<PatientDetailResponse>.Success(response, "Patient retrieved successfully");
    }
}
