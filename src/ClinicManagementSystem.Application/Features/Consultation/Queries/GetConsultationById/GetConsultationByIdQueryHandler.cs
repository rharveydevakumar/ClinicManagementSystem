using ClinicManagementSystem.Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ClinicManagementSystem.Application.DTOs.Consultation;
using ClinicManagementSystem.Application.Common.Interfaces;
using AutoMapper;

namespace ClinicManagementSystem.Application.Features.Consultation.Queries.GetConsultationById;

public class GetConsultationByIdQueryHandler : IRequestHandler<GetConsultationByIdQuery, Result<ConsultationDetailResponse>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetConsultationByIdQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result<ConsultationDetailResponse>> Handle(GetConsultationByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var consultation = await _context.Consultations
                .FirstOrDefaultAsync(c => c.ConsultationId == request.ConsultationId, cancellationToken);

            if (consultation == null)
                return Result<ConsultationDetailResponse>.Failure("Consultation not found");

            var response = _mapper.Map<ConsultationDetailResponse>(consultation);
            return Result<ConsultationDetailResponse>.Success(response);
        }
        catch (Exception ex)
        {
            return Result<ConsultationDetailResponse>.Failure($"Error fetching consultation: {ex.Message}");
        }
    }
}
