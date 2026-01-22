namespace ClinicManagementSystem.Domain.Common;

/// <summary>
/// Interface for multi-tenant entities
/// All entities implementing this interface will be filtered by TenantId automatically
/// </summary>
public interface ITenantEntity
{
    Guid TenantId { get; set; }
}
