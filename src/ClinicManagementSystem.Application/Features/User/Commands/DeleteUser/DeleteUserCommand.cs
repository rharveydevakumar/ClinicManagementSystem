using ClinicManagementSystem.Application.Common;
using MediatR;

namespace ClinicManagementSystem.Application.Features.User.Commands.DeleteUser;

public class DeleteUserCommand : IRequest<Result>
{
    public Guid UserId { get; set; }
}
