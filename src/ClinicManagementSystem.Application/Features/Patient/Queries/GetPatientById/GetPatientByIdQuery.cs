using ClinicManagementSystem.Application.Common;
using ClinicManagementSystem.Application.DTOs.Patient;
using MediatR;

namespace ClinicManagementSystem.Application.Features.Patient.Queries.GetPatientById;

public class GetPatientByIdQuery : IRequest<Result<PatientDetailResponse>>
{
    public Guid PatientId { get; set; }
}
