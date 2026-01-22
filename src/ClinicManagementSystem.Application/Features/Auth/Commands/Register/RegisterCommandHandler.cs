using ClinicManagementSystem.Application.Common;
using ClinicManagementSystem.Application.Common.Interfaces;
using ClinicManagementSystem.Application.DTOs.Auth;
using ClinicManagementSystem.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using DomainUser = ClinicManagementSystem.Domain.Entities.User;
using DomainTenant = ClinicManagementSystem.Domain.Entities.Tenant;

namespace ClinicManagementSystem.Application.Features.Auth.Commands.Register;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, Result<LoginResponse>>
{
    private readonly IApplicationDbContext _context;
    private readonly IJwtTokenService _jwtTokenService;

    public RegisterCommandHandler(IApplicationDbContext context, IJwtTokenService jwtTokenService)
    {
        _context = context;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<Result<LoginResponse>> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        // Check if email already exists
        var existingUser = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == request.Email.ToLower(), cancellationToken);

        if (existingUser != null)
        {
            return Result<LoginResponse>.Failure("Email is already registered");
        }

        // Generate tenant code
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
            SubscriptionPlan = request.SubscriptionPlan ?? "Trial",
            SubscriptionStatus = "Active",
            SubscriptionStartDate = DateTime.UtcNow,
            SubscriptionEndDate = DateTime.UtcNow.AddDays(30), // 30-day trial
            MaxUsers = 5,
            MaxPatientsPerMonth = 500,
            IsActive = true
        };

        _context.Tenants.Add(tenant);
        await _context.SaveChangesAsync(cancellationToken);

        // Create tenant-specific roles by copying from template roles (TenantId = null)
        var templateRoles = await _context.Roles
            .Include(r => r.RolePermissions)
            .Where(r => r.TenantId == null && r.IsSystemRole)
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

        // Get the Admin role for this tenant
        var adminRole = await _context.Roles
            .FirstOrDefaultAsync(r => r.TenantId == tenant.TenantId && r.RoleName == "Admin", cancellationToken);

        if (adminRole == null)
        {
            return Result<LoginResponse>.Failure("Failed to create tenant roles");
        }

        // Create admin user
        var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

        var user = new DomainUser
        {
            UserId = Guid.NewGuid(),
            TenantId = tenant.TenantId,
            Email = request.Email.ToLower(),
            PasswordHash = passwordHash,
            FirstName = request.FirstName,
            LastName = request.LastName,
            Phone = request.Phone,
            RoleId = adminRole.RoleId,
            IsActive = true,
            IsEmailVerified = false,
            FailedLoginAttempts = 0
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync(cancellationToken);

        // Load the role for JWT generation
        user.Role = adminRole;

        // Generate tokens
        var accessToken = _jwtTokenService.GenerateAccessToken(user);
        var refreshToken = _jwtTokenService.GenerateRefreshToken(user.UserId, request.IpAddress);

        // Save refresh token
        _context.RefreshTokens.Add(refreshToken);
        await _context.SaveChangesAsync(cancellationToken);

        var response = new LoginResponse
        {
            UserId = user.UserId,
            TenantId = user.TenantId,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Role = user.Role.RoleName,
            AccessToken = accessToken,
            RefreshToken = refreshToken.Token,
            ExpiresAt = refreshToken.ExpiresAt
        };

        return Result<LoginResponse>.Success(response, "Registration successful");
    }

    private string GenerateTenantCode(string clinicName)
    {
        // Remove special characters and spaces, take first 6 characters
        var code = new string(clinicName
            .ToUpper()
            .Where(c => char.IsLetterOrDigit(c))
            .Take(6)
            .ToArray());

        // If less than 6 characters, pad with random numbers
        if (code.Length < 6)
        {
            code += new Random().Next(100000, 999999).ToString()[..(6 - code.Length)];
        }

        return code;
    }
}
