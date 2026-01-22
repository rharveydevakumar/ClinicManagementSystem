using ClinicManagementSystem.Application.Common;
using MediatR;
using ClinicManagementSystem.Application.DTOs.Prescription;

namespace ClinicManagementSystem.Application.Features.Prescription.Queries.GetPrescriptionById;

public class GetPrescriptionByIdQuery : IRequest<Result<PrescriptionDetailResponse>>
{
    public Guid PrescriptionId { get; set; }
}
