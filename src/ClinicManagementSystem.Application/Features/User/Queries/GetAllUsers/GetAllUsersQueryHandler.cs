using ClinicManagementSystem.Application.Common;
using ClinicManagementSystem.Application.Common.Interfaces;
using ClinicManagementSystem.Application.DTOs.User;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagementSystem.Application.Features.User.Queries.GetAllUsers;

public class GetAllUsersQueryHandler : IRequestHandler<GetAllUsersQuery, Result<PaginatedResponse<UserResponse>>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetAllUsersQueryHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<PaginatedResponse<UserResponse>>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Users
            .Include(u => u.Role)
            .Where(u => u.TenantId == _currentUserService.TenantId)
            .AsNoTracking();

        if (!string.IsNullOrEmpty(request.Role))
            query = query.Where(u => u.Role.RoleName == request.Role);

        if (request.IsActive.HasValue)
            query = query.Where(u => u.IsActive == request.IsActive.Value);

        var totalCount = await query.CountAsync(cancellationToken);

        query = request.SortOrder?.ToLower() == "asc"
            ? query.OrderBy(u => EF.Property<object>(u, request.SortBy ?? "CreatedAt"))
            : query.OrderByDescending(u => EF.Property<object>(u, request.SortBy ?? "CreatedAt"));

        var users = await query
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(u => new UserResponse
            {
                UserId = u.UserId,
                Email = u.Email,
                FullName = $"{u.FirstName} {u.LastName}".Trim(),
                Phone = u.Phone,
                Role = u.Role.RoleName,
                IsActive = u.IsActive,
                CreatedAt = u.CreatedAt,
                LastLoginAt = u.LastLoginAt
            })
            .ToListAsync(cancellationToken);

        var response = new PaginatedResponse<UserResponse>(users, totalCount, request.Page, request.PageSize);
        return Result<PaginatedResponse<UserResponse>>.Success(response, "Users retrieved successfully");
    }
}
