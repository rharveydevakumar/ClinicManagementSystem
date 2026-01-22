using ClinicManagementSystem.Application.Common;
using ClinicManagementSystem.Application.Common.Interfaces;
using ClinicManagementSystem.Application.DTOs.Patient;
using ClinicManagementSystem.Domain.Entities;
using MediatR;
using System.Text.Json;
using DomainPatient = ClinicManagementSystem.Domain.Entities.Patient;

namespace ClinicManagementSystem.Application.Features.Patient.Commands.CreatePatient;

public class CreatePatientCommandHandler : IRequestHandler<CreatePatientCommand, Result<PatientResponse>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public CreatePatientCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<PatientResponse>> Handle(CreatePatientCommand request, CancellationToken cancellationToken)
    {
        // Generate patient number
        var patientNumber = GeneratePatientNumber();

        var patient = new DomainPatient
        {
            PatientId = Guid.NewGuid(),
            TenantId = _currentUserService.TenantId ?? throw new InvalidOperationException("TenantId is required"),
            PatientNumber = patientNumber,
            FirstName = request.FirstName,
            LastName = request.LastName,
            Gender = request.Gender,
            DateOfBirth = request.DateOfBirth,
            Age = request.DateOfBirth.HasValue ? CalculateAge(request.DateOfBirth.Value) : null,
            Phone = request.Phone,
            Email = request.Email,
            Address = request.Address,
            City = request.City,
            State = request.State,
            PinCode = request.PinCode,
            BloodGroup = request.BloodGroup,
            EmergencyContactName = request.EmergencyContactName,
            EmergencyContactPhone = request.EmergencyContactPhone,
            EmergencyContactRelation = request.EmergencyContactRelation,
            Allergies = request.Allergies != null ? JsonSerializer.Serialize(request.Allergies) : null,
            ChronicConditions = request.ChronicConditions != null ? JsonSerializer.Serialize(request.ChronicConditions) : null,
            Status = "Active",
            TotalVisits = 0
        };

        _context.Patients.Add(patient);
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

        return Result<PatientResponse>.Success(response, "Patient created successfully");
    }

    private string GeneratePatientNumber()
    {
        // Format: PT-YYYYMMDD-XXX
        var date = DateTime.UtcNow.ToString("yyyyMMdd");
        var random = new Random().Next(100, 999);
        return $"PT-{date}-{random}";
    }

    private int CalculateAge(DateTime dateOfBirth)
    {
        var today = DateTime.Today;
        var age = today.Year - dateOfBirth.Year;
        if (dateOfBirth.Date > today.AddYears(-age)) age--;
        return age;
    }
}
