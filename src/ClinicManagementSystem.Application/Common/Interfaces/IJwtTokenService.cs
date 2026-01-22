using ClinicManagementSystem.Domain.Entities;

namespace ClinicManagementSystem.Application.Common.Interfaces;

public interface IJwtTokenService
{
    string GenerateAccessToken(User user);
    RefreshToken GenerateRefreshToken(Guid userId, string ipAddress);
    Guid? ValidateAccessToken(string token);
}
