using ClinicManagementSystem.Application.Common;
using MediatR;

namespace ClinicManagementSystem.Application.Features.Tenant.Queries.GetAllTenants;

public class GetAllTenantsQuery : IRequest<Result<List<TenantResponse>>>
{
}

public class TenantResponse
{
    public Guid TenantId { get; set; }
    public string ClinicName { get; set; } = string.Empty;
    public string? ClinicType { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? Country { get; set; }
    public string? PinCode { get; set; }
    public string SubscriptionStatus { get; set; } = string.Empty;
    public string? SubscriptionPlan { get; set; }
    public bool IsActive { get; set; }
}
