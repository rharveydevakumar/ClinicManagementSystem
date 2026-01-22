using ClinicManagementSystem.Domain.Common;

namespace ClinicManagementSystem.Domain.Entities;

/// <summary>
/// Represents a user in the system (Admin, Doctor, Nurse, Receptionist, etc.)
/// </summary>
public class User : BaseEntity, ITenantEntity
{
    public Guid UserId { get; set; }
    public Guid TenantId { get; set; }

    // Authentication
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string? Salt { get; set; }

    // Profile
    public string FirstName { get; set; } = string.Empty;
    public string? LastName { get; set; }
    public string? Phone { get; set; }
    public string? Gender { get; set; } // 'Male', 'Female', 'Other'
    public DateTime? DateOfBirth { get; set; }
    public string? ProfilePictureUrl { get; set; }

    // Role - Foreign Key to Roles table
    public Guid RoleId { get; set; }

    // Status
    public bool IsActive { get; set; } = true;
    public bool IsEmailVerified { get; set; } = false;
    public DateTime? LastLoginAt { get; set; }
    public int FailedLoginAttempts { get; set; } = 0;
    public DateTime? LockedUntil { get; set; }

    // Navigation Properties
    public Tenant Tenant { get; set; } = null!;
    public Role Role { get; set; } = null!;
    public Doctor? DoctorProfile { get; set; } // If user is a doctor
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
}
