using Market.Application.Modules.Auth.Common;

namespace Market.Application.Modules.Auth.Commands.Refresh;

/// <summary>
/// Validates refresh tokens and rotates them into new token pairs.
/// </summary>
public sealed class RefreshTokenCommandHandler(
    IAppDbContext ctx,
    IJwtTokenService jwt,
    TimeProvider timeProvider)
    : IRequestHandler<
        RefreshTokenCommand,
        RefreshTokenCommandDto>
{
    private const string InvalidTokenMessage =
        "Refresh token je nevažeći ili je istekao.";

    // Prevent concurrent requests from being treated
    // as token theft immediately after rotation.
    private static readonly TimeSpan ReuseGracePeriod =
        TimeSpan.FromSeconds(30);

    public async Task<RefreshTokenCommandDto> Handle(
        RefreshTokenCommand request,
        CancellationToken ct)
    {
        // Hash the received token before searching the database.
        var incomingHash =
            jwt.HashRefreshToken(request.RefreshToken);

        // Load the refresh token together with its user account.
        var rt = await ctx.RefreshTokens
            .Include(x => x.User)
            .FirstOrDefaultAsync(x =>
                x.TokenHash == incomingHash
                && !x.IsDeleted, ct);

        if (rt is null)
        {
            throw new MarketUnauthorizedException(
                InvalidTokenMessage);
        }

        var user = rt.User;

        // Reject inactive accounts, invalid roles and outdated sessions.
        if (!user.IsEnabled
            || user.IsDeleted
            || user.Role is null
            || !Enum.IsDefined(user.Role.Value)
            || rt.TokenVersion != user.TokenVersion)
        {
            throw new MarketUnauthorizedException(
                InvalidTokenMessage);
        }

        var nowUtc =
            timeProvider.GetUtcNow().UtcDateTime;

        // Detect attempts to reuse an already revoked refresh token.
        if (rt.IsRevoked)
        {
            var rotatedRecently =
                rt.RevokedAtUtc is not null
                && nowUtc - rt.RevokedAtUtc.Value
                    < ReuseGracePeriod;

            // Revoke all sessions if suspicious token reuse is detected.
            if (!rotatedRecently)
            {
                await ctx.RevokeAllSessionsAsync(
                    user, nowUtc, ct);

                await ctx.SaveChangesAsync(ct);
            }

            throw new MarketUnauthorizedException(
                InvalidTokenMessage);
        }

        // Reject expired refresh tokens.
        if (rt.ExpiresAtUtc <= nowUtc)
        {
            throw new MarketUnauthorizedException(
                InvalidTokenMessage);
        }

        // Validate the device fingerprint when one was assigned.
        if (rt.Fingerprint is not null
            && rt.Fingerprint != request.Fingerprint)
        {
            throw new MarketUnauthorizedException(
                InvalidTokenMessage);
        }

        // Revoke the current refresh token before issuing a new one.
        rt.IsRevoked = true;
        rt.RevokedAtUtc = nowUtc;

        // Create a new token pair using the user's current role
        // and session version.
        var pair = ctx.StartSession(
            jwt,
            user,
            request.Fingerprint);

        try
        {
            await ctx.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            // Another request consumed or revoked this token. Never return the new pair.
            throw new MarketUnauthorizedException(InvalidTokenMessage);
        }

        // Return the new access and refresh tokens to the client.
        return new RefreshTokenCommandDto
        {
            AccessToken = pair.AccessToken,

            RefreshToken = pair.RefreshTokenRaw,

            AccessTokenExpiresAtUtc =
                pair.AccessTokenExpiresAtUtc,

            RefreshTokenExpiresAtUtc =
                pair.RefreshTokenExpiresAtUtc
        };
    }
}