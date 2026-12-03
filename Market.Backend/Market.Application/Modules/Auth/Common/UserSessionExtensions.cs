namespace Market.Application.Modules.Auth.Common;

/// <summary>
/// Provides shared operations for creating and revoking user sessions.
/// </summary>
public static class UserSessionExtensions
{
    /// <summary>
    /// Creates an access and refresh token pair and adds
    /// the refresh token hash to the database context.
    /// </summary>
    public static JwtTokenPair StartSession(
        this IAppDbContext ctx,
        IJwtTokenService jwt,
        MarketUserEntity user,
        string? fingerprint = null)
    {
        // Generate a new access and refresh token pair.
        var tokens = jwt.IssueTokens(user);

        // Store only the refresh token hash and its session metadata.
        ctx.RefreshTokens.Add(new RefreshTokenEntity
        {
            TokenHash = tokens.RefreshTokenHash,

            ExpiresAtUtc = tokens.RefreshTokenExpiresAtUtc,

            UserId = user.Id,

            Fingerprint = fingerprint,

            // Bind the refresh token to the current user session version.
            TokenVersion = user.TokenVersion
        });

        return tokens;
    }

    /// <summary>
    /// Revokes all active user sessions and invalidates
    /// previously issued access tokens.
    /// </summary>
    public static async Task RevokeAllSessionsAsync(
        this IAppDbContext ctx,
        MarketUserEntity user,
        DateTime nowUtc,
        CancellationToken ct)
    {
        // Retrieve all active refresh tokens belonging to the user.
        var activeTokens = await ctx.RefreshTokens
            .Where(x =>
                x.UserId == user.Id
                && !x.IsRevoked)
            .ToListAsync(ct);

        // Mark every active refresh token as revoked.
        foreach (var token in activeTokens)
        {
            token.IsRevoked = true;
            token.RevokedAtUtc = nowUtc;
        }

        // Soft-delete intentionally revoked sessions to prevent
        // them from triggering refresh token reuse detection.
        ctx.RefreshTokens.RemoveRange(activeTokens);

        // Invalidate all previously issued access and refresh tokens.
        user.TokenVersion++;
    }
}