using ClinicManagementSystem.Application.Common;
using ClinicManagementSystem.Application.DTOs.User;
using MediatR;

namespace ClinicManagementSystem.Application.Features.User.Queries.GetUserById;

public class GetUserByIdQuery : IRequest<Result<UserResponse>>
{
    public Guid UserId { get; set; }
}
