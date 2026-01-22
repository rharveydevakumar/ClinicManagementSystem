using ClinicManagementSystem.Application.Common;
using ClinicManagementSystem.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagementSystem.Application.Features.Patient.Queries.GetPatientVisitHistory;

public class GetPatientVisitHistoryQueryHandler : IRequestHandler<GetPatientVisitHistoryQuery, Result<PaginatedResponse<PatientVisitDto>>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetPatientVisitHistoryQueryHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<PaginatedResponse<PatientVisitDto>>> Handle(GetPatientVisitHistoryQuery request, CancellationToken cancellationToken)
    {
        var patient = await _context.Patients
            .FirstOrDefaultAsync(p => p.PatientId == request.PatientId && p.TenantId == _currentUserService.TenantId, cancellationToken);

        if (patient == null)
        {
            return Result<PaginatedResponse<PatientVisitDto>>.Failure("Patient not found");
        }

        var query = _context.Consultations
            .Where(c => c.PatientId == request.PatientId && c.TenantId == _currentUserService.TenantId)
            .Include(c => c.Doctor)
            .AsNoTracking();

        var totalCount = await query.CountAsync(cancellationToken);

        var visits = await query
            .OrderByDescending(c => c.CreatedAt)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(c => new PatientVisitDto
            {
                ConsultationId = c.ConsultationId,
                ConsultationDate = c.CreatedAt,
                DoctorName = "TBD", // Will be populated after Doctor navigation is included
                ChiefComplaint = c.ChiefComplaint,
                Diagnosis = c.FinalDiagnosis,
                PrescriptionId = null // Could be populated from Prescription table if needed
            })
            .ToListAsync(cancellationToken);

        var response = new PaginatedResponse<PatientVisitDto>(visits, totalCount, request.Page, request.PageSize);
        return Result<PaginatedResponse<PatientVisitDto>>.Success(response, "Visit history retrieved successfully");
    }
}
