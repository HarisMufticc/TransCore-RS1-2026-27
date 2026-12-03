using Market.Domain.Common;

namespace Market.Domain.Entities.Identity;

/// <summary>
/// Represents a user session with a securely stored refresh token.
/// </summary>
public sealed class RefreshTokenEntity : BaseEntity
{
    // Store the token hash instead of the raw refresh token.
    public string TokenHash { get; set; } = string.Empty;

    public DateTime ExpiresAtUtc { get; set; }

    public bool IsRevoked { get; set; }

    // Foreign key referencing the session owner.
    public int UserId { get; set; }

    public MarketUserEntity User { get; set; } = default!;

    // Optional identifier of the device associated with the session.
    public string? Fingerprint { get; set; }

    public DateTime? RevokedAtUtc { get; set; }

    // Stores the user's token version at the time of session creation.
    public int TokenVersion { get; set; }
}