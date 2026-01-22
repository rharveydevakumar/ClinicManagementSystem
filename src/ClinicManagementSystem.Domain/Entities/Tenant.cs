using ClinicManagementSystem.Domain.Common;

namespace ClinicManagementSystem.Domain.Entities;

/// <summary>
/// Represents a clinic organization (tenant) in the SaaS platform
/// </summary>
public class Tenant : BaseEntity
{
    public Guid TenantId { get; set; }
    public string TenantCode { get; set; } = string.Empty; // e.g., "apollo-clinic-chennai"
    public string ClinicName { get; set; } = string.Empty;
    public string? ClinicType { get; set; } // 'SingleDoctor', 'MultiDoctor', 'Hospital'

    // Contact Information
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? Country { get; set; }
    public string? PinCode { get; set; }

    // Subscription Details
    public string? SubscriptionPlan { get; set; } // 'Trial', 'Basic', 'Professional', 'Enterprise'
    public string SubscriptionStatus { get; set; } = "Active"; // 'Active', 'Suspended', 'Cancelled'
    public DateTime? SubscriptionStartDate { get; set; }
    public DateTime? SubscriptionEndDate { get; set; }
    public int MaxUsers { get; set; } = 5;
    public int MaxPatientsPerMonth { get; set; } = 500;

    // Settings (stored as JSON)
    public string? Settings { get; set; } // JSONB in database

    // Status
    public bool IsActive { get; set; } = true;

    // Navigation Properties
    public ICollection<User> Users { get; set; } = new List<User>();
    public ICollection<Patient> Patients { get; set; } = new List<Patient>();
    public ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();
}
