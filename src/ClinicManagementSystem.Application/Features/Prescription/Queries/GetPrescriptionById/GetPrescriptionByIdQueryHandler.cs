using ClinicManagementSystem.Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ClinicManagementSystem.Application.DTOs.Prescription;
using ClinicManagementSystem.Application.Common.Interfaces;
using AutoMapper;

namespace ClinicManagementSystem.Application.Features.Prescription.Queries.GetPrescriptionById;

public class GetPrescriptionByIdQueryHandler : IRequestHandler<GetPrescriptionByIdQuery, Result<PrescriptionDetailResponse>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetPrescriptionByIdQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result<PrescriptionDetailResponse>> Handle(GetPrescriptionByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var prescription = await _context.Prescriptions
                .Include(p => p.PrescriptionDetails)
                .Include(p => p.Doctor)
                .Include(p => p.Patient)
                .FirstOrDefaultAsync(p => p.PrescriptionId == request.PrescriptionId, cancellationToken);

            if (prescription == null)
                return Result<PrescriptionDetailResponse>.Failure("Prescription not found");

            var response = _mapper.Map<PrescriptionDetailResponse>(prescription);
            return Result<PrescriptionDetailResponse>.Success(response);
        }
        catch (Exception ex)
        {
            return Result<PrescriptionDetailResponse>.Failure($"Error fetching prescription: {ex.Message}");
        }
    }
}
