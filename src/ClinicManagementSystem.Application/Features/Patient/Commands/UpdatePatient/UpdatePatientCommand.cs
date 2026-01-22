using ClinicManagementSystem.Application.Common;
using ClinicManagementSystem.Application.DTOs.Patient;
using MediatR;

namespace ClinicManagementSystem.Application.Features.Patient.Commands.UpdatePatient;

public class UpdatePatientCommand : IRequest<Result<PatientResponse>>
{
    public Guid PatientId { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
}
