using ClinicManagementSystem.Application.Common;
using ClinicManagementSystem.Application.DTOs.User;
using MediatR;

namespace ClinicManagementSystem.Application.Features.User.Commands.UpdateUser;

public class UpdateUserCommand : IRequest<Result<UserResponse>>
{
    public Guid UserId { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Phone { get; set; }
    public bool? IsActive { get; set; }
}
