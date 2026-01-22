using ClinicManagementSystem.Application.Common;
using ClinicManagementSystem.Application.DTOs.User;
using MediatR;

namespace ClinicManagementSystem.Application.Features.User.Commands.CreateUser;

public class CreateUserCommand : IRequest<Result<UserResponse>>
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string? LastName { get; set; }
    public string Phone { get; set; } = string.Empty;
    public string? Gender { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string Role { get; set; } = "Staff";

    /// <summary>
    /// Optional TenantId for SuperAdmin to create users in specific tenants.
    /// If not provided, uses the current user's TenantId.
    /// </summary>
    public Guid? TenantId { get; set; }
}
