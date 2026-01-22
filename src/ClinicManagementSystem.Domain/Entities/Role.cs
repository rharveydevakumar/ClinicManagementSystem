using ClinicManagementSystem.Domain.Common;

namespace ClinicManagementSystem.Domain.Entities;

public class Role : BaseEntity
{
    public Guid RoleId { get; set; }

    /// <summary>
    /// TenantId is NULL for SuperAdmin roles, otherwise it's tenant-specific
    /// </summary>
    public Guid? TenantId { get; set; }

    public string RoleName { get; set; } = string.Empty;
    public string? Description { get; set; }

    /// <summary>
    /// SuperAdmin can access all tenants, created during system initialization
    /// </summary>
    public bool IsSuperAdmin { get; set; }

    /// <summary>
    /// System roles (SuperAdmin, Admin, Doctor, etc.) cannot be deleted
    /// </summary>
    public bool IsSystemRole { get; set; }

    public bool IsActive { get; set; } = true;

    // Navigation properties
    public Tenant? Tenant { get; set; }
    public ICollection<User> Users { get; set; } = new List<User>();
    public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}
