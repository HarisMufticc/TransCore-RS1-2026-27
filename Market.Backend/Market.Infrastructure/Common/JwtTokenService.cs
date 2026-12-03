using Market.Application.Abstractions;
using Market.Application.Common;
using Market.Shared.Options;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Market.Infrastructure.Common;

/// <summary>
/// Generates JWT access tokens and secure refresh tokens
/// for authenticated users.
/// </summary>
public sealed class JwtTokenService : IJwtTokenService
{
    private readonly JwtOptions _jwt;
    private readonly TimeProvider _time;

    public JwtTokenService(IOptions<JwtOptions> options, TimeProvider time)
    {
        _jwt = options?.Value
            ?? throw new ArgumentNullException(nameof(options));

        _time = time
            ?? throw new ArgumentNullException(nameof(time));
    }

    public JwtTokenPair IssueTokens(MarketUserEntity user)
    {
        // A user must have an assigned business role.
        var role = user.Role
            ?? throw new InvalidOperationException(
                "The user has no assigned role.");

        // Prevent token generation for invalid or inactive accounts.
        if (!Enum.IsDefined(role) || !user.IsEnabled || user.IsDeleted)
        {
            throw new InvalidOperationException(
                "The user cannot start a session.");
        }

        // Calculate token expiration times using the application's time provider.
        var nowInstant = _time.GetUtcNow();
        var nowUtc = nowInstant.UtcDateTime;

        var accessExpires = nowInstant
            .AddMinutes(_jwt.AccessTokenMinutes).UtcDateTime;

        var refreshExpires = nowInstant
            .AddDays(_jwt.RefreshTokenDays).UtcDateTime;

        // Store user identity, business role and session version in the JWT.
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),

            new(ClaimTypes.NameIdentifier, user.Id.ToString()),

            new(JwtRegisteredClaimNames.Email, user.Email),

            new("transcore_role", role.ToString()),

            new("ver", user.TokenVersion.ToString()),

            new(JwtRegisteredClaimNames.Iat,
                ToUnixTimeSeconds(nowInstant).ToString(),
                ClaimValueTypes.Integer64),

            new(JwtRegisteredClaimNames.Jti,
                Guid.NewGuid().ToString("N"))
        };

        // Sign the access token to protect its claims from modification.
        var signingKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_jwt.Key));

        var creds = new SigningCredentials(
            signingKey,
            SecurityAlgorithms.HmacSha256);

        // Create the JWT using the configured issuer, audience and lifetime.
        var jwt = new JwtSecurityToken(
            issuer: _jwt.Issuer,
            audience: _jwt.Audience,
            claims: claims,
            notBefore: nowUtc,
            expires: accessExpires,
            signingCredentials: creds
        );

        var accessToken = new JwtSecurityTokenHandler()
            .WriteToken(jwt);

        // Generate a cryptographically secure refresh token.
        var refreshRaw = SecureToken.Generate(64);

        // Only the hashed refresh token is stored in the database.
        var refreshHash = HashRefreshToken(refreshRaw);

        return new JwtTokenPair
        {
            AccessToken = accessToken,
            AccessTokenExpiresAtUtc = accessExpires,
            RefreshTokenRaw = refreshRaw,
            RefreshTokenHash = refreshHash,
            RefreshTokenExpiresAtUtc = refreshExpires
        };
    }

    // Hash the refresh token using the existing SHA-256 mechanism.
    public string HashRefreshToken(string rawToken)
        => SecureToken.Hash(rawToken);

    // Convert the issuance time to the standard JWT timestamp format.
    private static long ToUnixTimeSeconds(DateTimeOffset dto)
        => dto.ToUnixTimeSeconds();
}