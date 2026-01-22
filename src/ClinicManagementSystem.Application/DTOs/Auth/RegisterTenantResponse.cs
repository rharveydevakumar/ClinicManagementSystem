namespace ClinicManagementSystem.Application.DTOs.Auth;

public class RegisterTenantResponse
{
    public Guid TenantId { get; set; }
    public string TenantCode { get; set; } = string.Empty;
    public string ClinicName { get; set; } = string.Empty;
    public AdminUserResponse? AdminUser { get; set; }
    public string SubscriptionStatus { get; set; } = "Trial";
    public DateTime SubscriptionEndDate { get; set; }
}

public class AdminUserResponse
{
    public Guid UserId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
}
