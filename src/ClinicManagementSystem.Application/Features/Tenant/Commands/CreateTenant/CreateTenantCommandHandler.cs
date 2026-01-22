using ClinicManagementSystem.Application.Common;
using ClinicManagementSystem.Application.Common.Interfaces;
using ClinicManagementSystem.Application.Features.Tenant.Queries.GetAllTenants;
using ClinicManagementSystem.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using DomainTenant = ClinicManagementSystem.Domain.Entities.Tenant;

namespace ClinicManagementSystem.Application.Features.Tenant.Commands.CreateTenant;

public class CreateTenantCommandHandler : IRequestHandler<CreateTenantCommand, Result<TenantResponse>>
{
    private readonly IApplicationDbContext _context;

    public CreateTenantCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<TenantResponse>> Handle(CreateTenantCommand request, CancellationToken cancellationToken)
    {
        // Generate tenant code from clinic name
        var tenantCode = GenerateTenantCode(request.ClinicName);

        // Check if tenant code already exists
        var existingTenant = await _context.Tenants
            .FirstOrDefaultAsync(t => t.TenantCode == tenantCode, cancellationToken);

        if (existingTenant != null)
        {
            tenantCode = $"{tenantCode}{new Random().Next(100, 999)}";
        }

        // Create tenant
        var tenant = new DomainTenant
        {
            TenantId = Guid.NewGuid(),
            TenantCode = tenantCode,
            ClinicName = request.ClinicName,
            ClinicType = request.ClinicType,
            Email = request.Email,
            Phone = request.Phone,
            Address = request.Address,
            City = request.City,
            State = request.State,
            Country = request.Country,
            PinCode = request.PinCode,
            SubscriptionPlan = request.SubscriptionPlan ?? "Trial",
            SubscriptionStatus = "Active",
            SubscriptionStartDate = DateTime.UtcNow,
            SubscriptionEndDate = DateTime.UtcNow.AddDays(30),
            MaxUsers = request.MaxUsers,
            MaxPatientsPerMonth = request.MaxPatientsPerMonth,
            IsActive = true
        };

        _context.Tenants.Add(tenant);
        await _context.SaveChangesAsync(cancellationToken);

        // Create tenant-specific roles by copying from template roles (TenantId = null)
        var templateRoles = await _context.Roles
            .Include(r => r.RolePermissions)
            .Where(r => r.TenantId == null && r.IsSystemRole && !r.IsSuperAdmin)
            .ToListAsync(cancellationToken);

        foreach (var templateRole in templateRoles)
        {
            var tenantRole = new Role
            {
                RoleId = Guid.NewGuid(),
                TenantId = tenant.TenantId,
                RoleName = templateRole.RoleName,
                Description = templateRole.Description,
                IsSuperAdmin = false,
                IsSystemRole = templateRole.IsSystemRole,
                IsActive = true
            };

            _context.Roles.Add(tenantRole);
            await _context.SaveChangesAsync(cancellationToken);

            // Copy role permissions
            foreach (var rolePermission in templateRole.RolePermissions)
            {
                _context.RolePermissions.Add(new RolePermission
                {
                    RoleId = tenantRole.RoleId,
                    PermissionId = rolePermission.PermissionId,
                    AssignedAt = DateTime.UtcNow
                });
            }
        }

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

        return Result<TenantResponse>.Success(response, "Hospital created successfully");
    }

    private string GenerateTenantCode(string clinicName)
    {
        var code = new string(clinicName
            .ToUpper()
            .Where(c => char.IsLetterOrDigit(c))
            .Take(6)
            .ToArray());

        if (code.Length < 6)
        {
            code += new Random().Next(100000, 999999).ToString()[..(6 - code.Length)];
        }

        return code;
    }
}
