using ClinicManagementSystem.Application.Common;
using MediatR;
using ClinicManagementSystem.Application.DTOs.Consultation;
using ClinicManagementSystem.Application.Common.Interfaces;
using AutoMapper;
using System.Text.Json;

namespace ClinicManagementSystem.Application.Features.Consultation.Commands.UpdateConsultation;

public class UpdateConsultationCommandHandler : IRequestHandler<UpdateConsultationCommand, Result<ConsultationResponse>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public UpdateConsultationCommandHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result<ConsultationResponse>> Handle(UpdateConsultationCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var consultation = await _context.Consultations.FindAsync(new object[] { request.ConsultationId }, cancellationToken: cancellationToken);
            if (consultation == null)
                return Result<ConsultationResponse>.Failure("Consultation not found");

            consultation.ProvisionalDiagnosis = request.Diagnosis ?? consultation.ProvisionalDiagnosis;
            consultation.TreatmentPlan = request.Treatment ?? consultation.TreatmentPlan;
            if (request.Vitals != null)
                consultation.Vitals = System.Text.Json.JsonSerializer.Serialize(request.Vitals);

            consultation.UpdatedAt = DateTime.UtcNow;

            _context.Consultations.Update(consultation);
            await _context.SaveChangesAsync(cancellationToken);

            var response = _mapper.Map<ConsultationResponse>(consultation);
            return Result<ConsultationResponse>.Success(response);
        }
        catch (Exception ex)
        {
            return Result<ConsultationResponse>.Failure($"Error updating consultation: {ex.Message}");
        }
    }
}
