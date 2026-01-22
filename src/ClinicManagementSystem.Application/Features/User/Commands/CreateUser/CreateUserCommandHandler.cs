using BCrypt.Net;
using ClinicManagementSystem.Application.Common;
using ClinicManagementSystem.Application.Common.Interfaces;
using ClinicManagementSystem.Application.DTOs.User;
using ClinicManagementSystem.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using DomainUser = ClinicManagementSystem.Domain.Entities.User;

namespace ClinicManagementSystem.Application.Features.User.Commands.CreateUser;

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Result<UserResponse>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public CreateUserCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<UserResponse>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        // Determine target tenant: use provided TenantId (for SuperAdmin) or current user's TenantId
        var targetTenantId = request.TenantId ?? _currentUserService.TenantId;

        if (!targetTenantId.HasValue)
        {
            return Result<UserResponse>.Failure("TenantId is required");
        }

        // Check if email already exists in target tenant
        var existingUser = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == request.Email.ToLower() && u.TenantId == targetTenantId, cancellationToken);

        if (existingUser != null)
        {
            return Result<UserResponse>.Failure("Email already exists in this tenant");
        }

        // Get the role for target tenant
        var role = await _context.Roles
            .FirstOrDefaultAsync(r => r.TenantId == targetTenantId && r.RoleName == request.Role, cancellationToken);

        if (role == null)
        {
            return Result<UserResponse>.Failure($"Role '{request.Role}' not found for this tenant");
        }

        var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

        var user = new DomainUser
        {
            UserId = Guid.NewGuid(),
            TenantId = targetTenantId.Value,
            Email = request.Email.ToLower(),
            PasswordHash = passwordHash,
            FirstName = request.FirstName,
            LastName = request.LastName,
            Phone = request.Phone,
            Gender = request.Gender,
            DateOfBirth = request.DateOfBirth,
            RoleId = role.RoleId,
            IsActive = true,
            IsEmailVerified = false
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync(cancellationToken);

        // Load the role for response
        user.Role = role;

        var response = new UserResponse
        {
            UserId = user.UserId,
            Email = user.Email,
            FullName = $"{user.FirstName} {user.LastName}".Trim(),
            Phone = user.Phone,
            Role = user.Role.RoleName,
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt
        };

        return Result<UserResponse>.Success(response, "User created successfully");
    }
}
