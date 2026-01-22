using ClinicManagementSystem.Application.Common;
using ClinicManagementSystem.Application.DTOs.Auth;
using MediatR;

namespace ClinicManagementSystem.Application.Features.Auth.Commands.Register;

public class RegisterCommand : IRequest<Result<LoginResponse>>
{
    public string ClinicName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string ConfirmPassword { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string? LastName { get; set; }
    public string Phone { get; set; } = string.Empty;
    public string? SubscriptionPlan { get; set; }
    public string IpAddress { get; set; } = string.Empty;
}
