using ClinicManagementSystem.Application.Common;
using ClinicManagementSystem.Application.Features.Tenant.Queries.GetAllTenants;
using MediatR;

namespace ClinicManagementSystem.Application.Features.Tenant.Commands.CreateTenant;

public class CreateTenantCommand : IRequest<Result<TenantResponse>>
{
    public string ClinicName { get; set; } = string.Empty;
    public string? ClinicType { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? Country { get; set; }
    public string? PinCode { get; set; }
    public string? SubscriptionPlan { get; set; }
    public int MaxUsers { get; set; } = 5;
    public int MaxPatientsPerMonth { get; set; } = 500;
}
