namespace ClinicManagementSystem.Domain.Entities;

/// <summary>
/// Represents a JWT refresh token for user authentication
/// </summary>
public class RefreshToken
{
    public Guid TokenId { get; set; }
    public Guid UserId { get; set; }

    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string? CreatedByIp { get; set; }

    public DateTime? RevokedAt { get; set; }
    public string? RevokedByIp { get; set; }
    public string? ReplacedByToken { get; set; }

    // Computed Properties
    public bool IsExpired => DateTime.UtcNow >= ExpiresAt;
    public bool IsRevoked => RevokedAt != null;
    public bool IsActive => !IsRevoked && !IsExpired;

    // Navigation Properties
    public User User { get; set; } = null!;
}
