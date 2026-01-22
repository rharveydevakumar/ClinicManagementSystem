using ClinicManagementSystem.Application.Common;
using MediatR;
using ClinicManagementSystem.Application.DTOs.Consultation;

namespace ClinicManagementSystem.Application.Features.Consultation.Queries.GetConsultationById;

public class GetConsultationByIdQuery : IRequest<Result<ConsultationDetailResponse>>
{
    public Guid ConsultationId { get; set; }
}
