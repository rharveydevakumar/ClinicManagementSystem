using ClinicManagementSystem.Application.Common;
using ClinicManagementSystem.Application.Common.Interfaces;
using ClinicManagementSystem.Application.DTOs.Patient;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagementSystem.Application.Features.Patient.Queries.SearchPatients;

public class SearchPatientsQueryHandler : IRequestHandler<SearchPatientsQuery, Result<PaginatedResponse<PatientResponse>>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public SearchPatientsQueryHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<PaginatedResponse<PatientResponse>>> Handle(SearchPatientsQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Patients
            .Where(p => p.TenantId == _currentUserService.TenantId)
            .AsNoTracking();

        if (!string.IsNullOrEmpty(request.SearchTerm))
        {
            var searchLower = request.SearchTerm.ToLower();
            query = query.Where(p => 
                p.FirstName.ToLower().Contains(searchLower) ||
                p.LastName!.ToLower().Contains(searchLower) ||
                p.PatientNumber.Contains(request.SearchTerm));
        }

        if (!string.IsNullOrEmpty(request.Phone))
        {
            query = query.Where(p => p.Phone == request.Phone);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var patients = await query
            .OrderByDescending(p => p.CreatedAt)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(p => new PatientResponse
            {
                PatientId = p.PatientId,
                PatientNumber = p.PatientNumber,
                FullName = $"{p.FirstName} {p.LastName}".Trim(),
                Gender = p.Gender,
                Age = p.Age,
                Phone = p.Phone,
                BloodGroup = p.BloodGroup,
                TotalVisits = p.TotalVisits,
                LastVisitDate = p.LastVisitDate,
                Status = p.Status
            })
            .ToListAsync(cancellationToken);

        var response = new PaginatedResponse<PatientResponse>(patients, totalCount, request.Page, request.PageSize);
        return Result<PaginatedResponse<PatientResponse>>.Success(response, "Patients retrieved successfully");
    }
}
