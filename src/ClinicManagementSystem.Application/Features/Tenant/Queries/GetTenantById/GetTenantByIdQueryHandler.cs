using ClinicManagementSystem.Application.Common;
using ClinicManagementSystem.Application.Common.Interfaces;
using ClinicManagementSystem.Application.Features.Tenant.Queries.GetAllTenants;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagementSystem.Application.Features.Tenant.Queries.GetTenantById;

public class GetTenantByIdQueryHandler : IRequestHandler<GetTenantByIdQuery, Result<TenantResponse>>
{
    private readonly IApplicationDbContext _context;

    public GetTenantByIdQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<TenantResponse>> Handle(GetTenantByIdQuery request, CancellationToken cancellationToken)
    {
        var tenant = await _context.Tenants
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.TenantId == request.TenantId, cancellationToken);

        if (tenant == null)
        {
            return Result<TenantResponse>.Failure("Hospital not found");
        }

        var response = new TenantResponse
        {
            TenantId = tenant.TenantId,
            ClinicName = tenant.ClinicName,
            ClinicType = tenant.ClinicType,
            Email = tenant.Email,
            Phone = tenant.Phone,
            Address = tenant.Address,
            City = tenant.City,
            State = tenant.State,
            Country = tenant.Country,
            PinCode = tenant.PinCode,
            SubscriptionStatus = tenant.SubscriptionStatus,
            SubscriptionPlan = tenant.SubscriptionPlan,
            IsActive = tenant.IsActive
        };

        return Result<TenantResponse>.Success(response);
    }
}
