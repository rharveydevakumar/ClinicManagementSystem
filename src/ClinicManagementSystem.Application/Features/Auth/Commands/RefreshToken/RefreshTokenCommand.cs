using ClinicManagementSystem.Application.Common;
using ClinicManagementSystem.Application.DTOs.Auth;
using MediatR;

namespace ClinicManagementSystem.Application.Features.Auth.Commands.RefreshToken;

public class RefreshTokenCommand : IRequest<Result<LoginResponse>>
{
    public string RefreshToken { get; set; } = string.Empty;
    public string IpAddress { get; set; } = string.Empty;
}
