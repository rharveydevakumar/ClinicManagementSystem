using ClinicManagementSystem.Application.Common;
using ClinicManagementSystem.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagementSystem.Application.Features.Doctor.Queries.SearchDoctors;

public class SearchDoctorsQueryHandler : IRequestHandler<SearchDoctorsQuery, Result<List<DoctorResponse>>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public SearchDoctorsQueryHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<List<DoctorResponse>>> Handle(SearchDoctorsQuery request, CancellationToken cancellationToken)
    {
        var tenantId = _currentUserService.TenantId;

        var query = _context.Doctors
            .Where(d => d.User!.TenantId == tenantId)
            .Include(d => d.User)
            .AsNoTracking();

        if (!string.IsNullOrEmpty(request.SearchTerm))
        {
            var searchLower = request.SearchTerm.ToLower();
            query = query.Where(d =>
                d.User!.FirstName.ToLower().Contains(searchLower) ||
                d.User!.LastName!.ToLower().Contains(searchLower) ||
                d.Specialization.ToLower().Contains(searchLower));
        }

        var doctors = await query
            .Select(d => new DoctorResponse
            {
                DoctorId = d.DoctorId,
                FirstName = d.User!.FirstName,
                LastName = d.User!.LastName ?? string.Empty,
                Specialization = d.Specialization,
                Qualification = d.Qualification,
                ConsultationFee = d.ConsultationFee,
                IsAvailable = true // Can be enhanced with schedule check
            })
            .OrderBy(d => d.FirstName)
            .ToListAsync(cancellationToken);

        return Result<List<DoctorResponse>>.Success(doctors);
    }
}
