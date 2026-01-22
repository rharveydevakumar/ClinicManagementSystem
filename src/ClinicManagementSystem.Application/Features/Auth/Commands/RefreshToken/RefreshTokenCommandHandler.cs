using ClinicManagementSystem.Application.Common;
using ClinicManagementSystem.Application.Common.Interfaces;
using ClinicManagementSystem.Application.DTOs.Auth;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagementSystem.Application.Features.Auth.Commands.RefreshToken;

public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, Result<LoginResponse>>
{
    private readonly IApplicationDbContext _context;
    private readonly IJwtTokenService _jwtTokenService;

    public RefreshTokenCommandHandler(IApplicationDbContext context, IJwtTokenService jwtTokenService)
    {
        _context = context;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<Result<LoginResponse>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        // Find refresh token
        var refreshToken = await _context.RefreshTokens
            .Include(rt => rt.User)
                .ThenInclude(u => u.Tenant)
            .Include(rt => rt.User)
                .ThenInclude(u => u.Role)
            .FirstOrDefaultAsync(rt => rt.Token == request.RefreshToken, cancellationToken);

        if (refreshToken == null)
        {
            return Result<LoginResponse>.Failure("Invalid refresh token");
        }

        // Check if token is expired
        if (refreshToken.IsExpired)
        {
            return Result<LoginResponse>.Failure("Refresh token has expired");
        }

        // Check if token is revoked
        if (refreshToken.IsRevoked)
        {
            return Result<LoginResponse>.Failure("Refresh token has been revoked");
        }

        var user = refreshToken.User;

        // Check if user is active
        if (!user.IsActive)
        {
            return Result<LoginResponse>.Failure("Your account has been deactivated");
        }

        // Check if tenant is active
        if (!user.Tenant.IsActive)
        {
            return Result<LoginResponse>.Failure("Your clinic subscription is inactive");
        }

        // Generate new tokens
        var accessToken = _jwtTokenService.GenerateAccessToken(user);
        var newRefreshToken = _jwtTokenService.GenerateRefreshToken(user.UserId, request.IpAddress);

        // Revoke old refresh token and save new one
        refreshToken.RevokedAt = DateTime.UtcNow;
        refreshToken.RevokedByIp = request.IpAddress;
        refreshToken.ReplacedByToken = newRefreshToken.Token;

        _context.RefreshTokens.Add(newRefreshToken);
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
            RefreshToken = newRefreshToken.Token,
            ExpiresAt = newRefreshToken.ExpiresAt
        };

        return Result<LoginResponse>.Success(response, "Token refreshed successfully");
    }
}
