using ClinicManagementSystem.Application.Common;
using ClinicManagementSystem.Application.DTOs.User;
using MediatR;

namespace ClinicManagementSystem.Application.Features.User.Queries.GetUsersByTenant;

public class GetUsersByTenantQuery : IRequest<Result<List<UserResponse>>>
{
    public Guid TenantId { get; set; }
    public string? Role { get; set; }
    public bool? IsActive { get; set; }
}
