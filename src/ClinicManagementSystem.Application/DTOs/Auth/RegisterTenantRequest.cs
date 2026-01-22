namespace ClinicManagementSystem.Application.DTOs.Auth;

public class RegisterTenantRequest
{
    public string ClinicName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string AdminFirstName { get; set; } = string.Empty;
    public string AdminLastName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string ClinicType { get; set; } = "MultiDoctor";
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? Country { get; set; }
    public string? PinCode { get; set; }
}
