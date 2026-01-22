using ClinicManagementSystem.Application.Common;
using ClinicManagementSystem.Application.Common.Interfaces;
using ClinicManagementSystem.Application.Features.Tenant.Queries.GetAllTenants;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagementSystem.Application.Features.Tenant.Commands.UpdateTenant;

public class UpdateTenantCommandHandler : IRequestHandler<UpdateTenantCommand, Result<TenantResponse>>
{
    private readonly IApplicationDbContext _context;

    public UpdateTenantCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<TenantResponse>> Handle(UpdateTenantCommand request, CancellationToken cancellationToken)
    {
        var tenant = await _context.Tenants
            .FirstOrDefaultAsync(t => t.TenantId == request.TenantId, cancellationToken);

        if (tenant == null)
        {
            return Result<TenantResponse>.Failure("Hospital not found");
        }

        // Update only provided fields
        if (!string.IsNullOrEmpty(request.ClinicName))
            tenant.ClinicName = request.ClinicName;

        if (request.ClinicType != null)
            tenant.ClinicType = request.ClinicType;

        if (request.Email != null)
            tenant.Email = request.Email;

        if (request.Phone != null)
            tenant.Phone = request.Phone;

        if (request.Address != null)
            tenant.Address = request.Address;

        if (request.City != null)
            tenant.City = request.City;

        if (request.State != null)
            tenant.State = request.State;

        if (request.Country != null)
            tenant.Country = request.Country;

        if (request.PinCode != null)
            tenant.PinCode = request.PinCode;

        if (request.SubscriptionPlan != null)
            tenant.SubscriptionPlan = request.SubscriptionPlan;

        if (request.SubscriptionStatus != null)
            tenant.SubscriptionStatus = request.SubscriptionStatus;

        if (request.MaxUsers.HasValue)
            tenant.MaxUsers = request.MaxUsers.Value;

        if (request.MaxPatientsPerMonth.HasValue)
            tenant.MaxPatientsPerMonth = request.MaxPatientsPerMonth.Value;

        if (request.IsActive.HasValue)
            tenant.IsActive = request.IsActive.Value;

        await _context.SaveChangesAsync(cancellationToken);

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

        return Result<TenantResponse>.Success(response, "Hospital updated successfully");
    }
}
