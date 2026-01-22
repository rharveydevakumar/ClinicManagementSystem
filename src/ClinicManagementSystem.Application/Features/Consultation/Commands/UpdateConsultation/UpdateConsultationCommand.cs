using ClinicManagementSystem.Application.Common;
using MediatR;
using ClinicManagementSystem.Application.DTOs.Consultation;

namespace ClinicManagementSystem.Application.Features.Consultation.Commands.UpdateConsultation;

public class UpdateConsultationCommand : IRequest<Result<ConsultationResponse>>
{
    public Guid ConsultationId { get; set; }
    public string? Diagnosis { get; set; }
    public string? Treatment { get; set; }
    public VitalsDto? Vitals { get; set; }
}
