using ClinicManagementSystem.Application.Common;
using ClinicManagementSystem.Application.Common.Interfaces;
using ClinicManagementSystem.Application.DTOs.User;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagementSystem.Application.Features.User.Queries.GetUsersByTenant;

public class GetUsersByTenantQueryHandler : IRequestHandler<GetUsersByTenantQuery, Result<List<UserResponse>>>
{
    private readonly IApplicationDbContext _context;

    public GetUsersByTenantQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<UserResponse>>> Handle(GetUsersByTenantQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Users
            .AsNoTracking()
            .Include(u => u.Role)
            .Where(u => u.TenantId == request.TenantId);

        if (!string.IsNullOrEmpty(request.Role))
        {
            query = query.Where(u => u.Role.RoleName == request.Role);
        }

        if (request.IsActive.HasValue)
        {
            query = query.Where(u => u.IsActive == request.IsActive.Value);
        }

        var users = await query
            .OrderBy(u => u.FirstName)
            .Select(u => new UserResponse
            {
                UserId = u.UserId,
                Email = u.Email,
                FullName = $"{u.FirstName} {u.LastName}".Trim(),
                Phone = u.Phone ?? string.Empty,
                Role = u.Role.RoleName,
                IsActive = u.IsActive,
                CreatedAt = u.CreatedAt,
                LastLoginAt = u.LastLoginAt
            })
            .ToListAsync(cancellationToken);

        return Result<List<UserResponse>>.Success(users);
    }
}
