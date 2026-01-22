using ClinicManagementSystem.Application.Common;
using ClinicManagementSystem.Application.Features.Tenant.Queries.GetAllTenants;
using MediatR;

namespace ClinicManagementSystem.Application.Features.Tenant.Queries.GetTenantById;

public class GetTenantByIdQuery : IRequest<Result<TenantResponse>>
{
    public Guid TenantId { get; set; }
}
