namespace ClinicManagementSystem.Domain.Entities;

/// <summary>
/// Represents an audit log entry for tracking changes
/// </summary>
public class AuditLog
{
    public Guid AuditId { get; set; }
    public Guid? TenantId { get; set; }

    public Guid? UserId { get; set; }

    public string Action { get; set; } = string.Empty; // 'Create', 'Update', 'Delete', 'Login', 'Logout'
    public string? EntityType { get; set; } // 'Patient', 'Appointment', 'Invoice'
    public Guid? EntityId { get; set; }

    public string? OldValues { get; set; } // JSONB
    public string? NewValues { get; set; } // JSONB

    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }

    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    // Navigation Properties
    public Tenant? Tenant { get; set; }
    public User? User { get; set; }
}
