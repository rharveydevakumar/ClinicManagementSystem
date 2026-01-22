using ClinicManagementSystem.Application.Common;
using ClinicManagementSystem.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagementSystem.Application.Features.Tenant.Queries.GetAllTenants;

public class GetAllTenantsQueryHandler : IRequestHandler<GetAllTenantsQuery, Result<List<TenantResponse>>>
{
    private readonly IApplicationDbContext _context;

    public GetAllTenantsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<TenantResponse>>> Handle(GetAllTenantsQuery request, CancellationToken cancellationToken)
    {
        var tenants = await _context.Tenants
            .AsNoTracking()
            .OrderBy(t => t.ClinicName)
            .Select(t => new TenantResponse
            {
                TenantId = t.TenantId,
                ClinicName = t.ClinicName,
                ClinicType = t.ClinicType,
                Email = t.Email,
                Phone = t.Phone,
                Address = t.Address,
                City = t.City,
                State = t.State,
                Country = t.Country,
                PinCode = t.PinCode,
                SubscriptionStatus = t.SubscriptionStatus,
                SubscriptionPlan = t.SubscriptionPlan,
                IsActive = t.IsActive
            })
            .ToListAsync(cancellationToken);

        return Result<List<TenantResponse>>.Success(tenants);
    }
}
