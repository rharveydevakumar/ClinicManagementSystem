using ClinicManagementSystem.Application.Common;
using ClinicManagementSystem.Application.Features.Tenant.Queries.GetAllTenants;
using MediatR;

namespace ClinicManagementSystem.Application.Features.Tenant.Commands.UpdateTenant;

public class UpdateTenantCommand : IRequest<Result<TenantResponse>>
{
    public Guid TenantId { get; set; }
    public string? ClinicName { get; set; }
    public string? ClinicType { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? Country { get; set; }
    public string? PinCode { get; set; }
    public string? SubscriptionPlan { get; set; }
    public string? SubscriptionStatus { get; set; }
    public int? MaxUsers { get; set; }
    public int? MaxPatientsPerMonth { get; set; }
    public bool? IsActive { get; set; }
}
