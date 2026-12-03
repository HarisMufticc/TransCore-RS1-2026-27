using Market.Application.Modules.Auth.Common;

namespace Market.Application.Modules.Auth.Commands.Login;

/// <summary>
/// Authenticates users and creates a new access and refresh token pair.
/// </summary>
public sealed class LoginCommandHandler(
    IAppDbContext ctx,
    IJwtTokenService jwt,
    IPasswordHasher<MarketUserEntity> hasher)
    : IRequestHandler<LoginCommand, LoginCommandDto>
{
    // Use the same error message for all failed login attempts
    // to prevent user enumeration.
    private const string InvalidCredentialsMessage =
        "Pogrešan email ili lozinka.";

    public async Task<LoginCommandDto> Handle(
        LoginCommand request,
        CancellationToken ct)
    {
        // Normalize the email before searching the database.
        var email = request.Email
            .Trim()
            .ToLowerInvariant();

        // Only active, non-deleted users with an assigned role
        // are allowed to authenticate.
        var user = await ctx.Users
            .FirstOrDefaultAsync(x =>
                x.Email.ToLower() == email
                && x.IsEnabled
                && !x.IsDeleted
                && x.Role != null, ct)
            ?? throw new MarketUnauthorizedException(
                InvalidCredentialsMessage);

        // Ensure that the assigned role is a valid business role.
        if (!Enum.IsDefined(user.Role!.Value))
        {
            throw new MarketUnauthorizedException(
                InvalidCredentialsMessage);
        }

        // Verify the submitted password against the stored hash.
        var verify = hasher.VerifyHashedPassword(
            user,
            user.PasswordHash,
            request.Password);

        if (verify == PasswordVerificationResult.Failed)
        {
            throw new MarketUnauthorizedException(
                InvalidCredentialsMessage);
        }

        // Upgrade the password hash when the hashing configuration changes.
        if (verify == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = hasher.HashPassword(
                user,
                request.Password);
        }

        // Create a new authenticated session using the existing
        // access and refresh token mechanism.
        var tokens = ctx.StartSession(
            jwt,
            user,
            request.Fingerprint);

        // Persist the refresh token hash and any password hash changes.
        await ctx.SaveChangesAsync(ct);

        // Return the tokens and their expiration times to the client.
        return new LoginCommandDto
        {
            AccessToken = tokens.AccessToken,

            RefreshToken = tokens.RefreshTokenRaw,

            AccessTokenExpiresAtUtc =
                tokens.AccessTokenExpiresAtUtc,

            RefreshTokenExpiresAtUtc =
                tokens.RefreshTokenExpiresAtUtc
        };
    }
}