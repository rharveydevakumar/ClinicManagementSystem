using ClinicManagementSystem.Application.Common;
using ClinicManagementSystem.Application.DTOs.User;
using MediatR;

namespace ClinicManagementSystem.Application.Features.User.Queries.GetAllUsers;

public class GetAllUsersQuery : IRequest<Result<PaginatedResponse<UserResponse>>>
{
    public string? Role { get; set; }
    public bool? IsActive { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string? SortBy { get; set; } = "CreatedAt";
    public string? SortOrder { get; set; } = "desc";
}
