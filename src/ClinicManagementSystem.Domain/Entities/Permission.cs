using ClinicManagementSystem.Domain.Common;

namespace ClinicManagementSystem.Domain.Entities;

public class Permission : BaseEntity
{
    public Guid PermissionId { get; set; }

    /// <summary>
    /// Module/Resource name (e.g., "Patients", "Appointments", "Billing")
    /// </summary>
    public string Module { get; set; } = string.Empty;

    /// <summary>
    /// Permission key (e.g., "patients.create", "appointments.view", "billing.delete")
    /// </summary>
    public string PermissionKey { get; set; } = string.Empty;

    /// <summary>
    /// Display name for UI
    /// </summary>
    public string DisplayName { get; set; } = string.Empty;

    public string? Description { get; set; }

    /// <summary>
    /// Category for grouping (e.g., "Create", "Read", "Update", "Delete", "Manage")
    /// </summary>
    public string Category { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    // Navigation properties
    public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}
