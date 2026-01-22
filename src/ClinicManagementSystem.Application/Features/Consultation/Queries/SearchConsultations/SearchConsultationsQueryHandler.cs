using ClinicManagementSystem.Application.Common;
using ClinicManagementSystem.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagementSystem.Application.Features.Consultation.Queries.SearchConsultations;

public class SearchConsultationsQueryHandler : IRequestHandler<SearchConsultationsQuery, Result<List<ConsultationListResponse>>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public SearchConsultationsQueryHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<List<ConsultationListResponse>>> Handle(SearchConsultationsQuery request, CancellationToken cancellationToken)
    {
        var tenantId = _currentUserService.TenantId;

        var query = _context.Consultations
            .Where(c => c.TenantId == tenantId)
            .Include(c => c.Patient)
            .Include(c => c.Doctor)
            .ThenInclude(d => d.User)
            .AsNoTracking();

        if (request.PatientId.HasValue)
        {
            query = query.Where(c => c.PatientId == request.PatientId.Value);
        }

        if (request.DoctorId.HasValue)
        {
            query = query.Where(c => c.DoctorId == request.DoctorId.Value);
        }

        if (request.FromDate.HasValue)
        {
            query = query.Where(c => c.CreatedAt >= request.FromDate.Value);
        }

        if (request.ToDate.HasValue)
        {
            query = query.Where(c => c.CreatedAt <= request.ToDate.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var consultations = await query
            .OrderByDescending(c => c.CreatedAt)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(c => new ConsultationListResponse
            {
                ConsultationId = c.ConsultationId,
                PatientId = c.PatientId,
                PatientName = $"{c.Patient!.FirstName} {c.Patient!.LastName}".Trim(),
                DoctorId = c.DoctorId,
                DoctorName = $"{c.Doctor!.User!.FirstName} {c.Doctor!.User!.LastName}".Trim(),
                ChiefComplaint = c.ChiefComplaint ?? string.Empty,
                Diagnosis = c.FinalDiagnosis ?? string.Empty,
                ConsultationDate = c.CreatedAt,
                Status = c.FollowUpRequired ? "Follow-up Required" : "Completed"
            })
            .ToListAsync(cancellationToken);

        return Result<List<ConsultationListResponse>>.Success(consultations);
    }
}
