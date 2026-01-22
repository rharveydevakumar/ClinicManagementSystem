using ClinicManagementSystem.Application.Common;
using ClinicManagementSystem.Application.DTOs.Patient;
using MediatR;

namespace ClinicManagementSystem.Application.Features.Patient.Commands.CreatePatient;

public class CreatePatientCommand : IRequest<Result<PatientResponse>>
{
    public string FirstName { get; set; } = string.Empty;
    public string? LastName { get; set; }
    public string? Gender { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? PinCode { get; set; }
    public string? BloodGroup { get; set; }
    public string? EmergencyContactName { get; set; }
    public string? EmergencyContactPhone { get; set; }
    public string? EmergencyContactRelation { get; set; }
    public List<string>? Allergies { get; set; }
    public List<string>? ChronicConditions { get; set; }
}
