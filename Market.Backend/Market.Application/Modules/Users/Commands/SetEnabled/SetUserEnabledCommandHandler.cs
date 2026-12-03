using Market.Application.Modules.Auth.Common;
using Market.Application.Modules.Users.Common;

namespace Market.Application.Modules.Users.Commands.SetEnabled;

/// <summary>
/// Changes employee account availability while preserving
/// historical business records and session security.
/// </summary>
public sealed class SetUserEnabledCommandHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser,
    TimeProvider timeProvider)
    : IRequestHandler<SetUserEnabledCommand, Unit>
{
    public async Task<Unit> Handle(
        SetUserEnabledCommand request,
        CancellationToken ct)
    {
        // Ensure that only an active owner can manage account status.
        await UserManagementRules.EnsureOwnerAsync(
            ctx,
            currentUser,
            ct);

        // Retrieve the employee and protect the owner account.
        var user = await UserManagementRules.GetEmployeeAsync(
            ctx,
            request.Id,
            ct);

        // Avoid unnecessary changes when the account
        // already has the requested status.
        if (user.IsEnabled == request.IsEnabled)
        {
            return Unit.Value;
        }

        // Update the employee account status.
        user.IsEnabled = request.IsEnabled;

        // Retrieve the current UTC time.
        var nowUtc = timeProvider
            .GetUtcNow()
            .UtcDateTime;

        // Invalidate unused password reset tokens
        // when the employee account is deactivated.
        if (!request.IsEnabled)
        {
            var resetTokens = await ctx.PasswordResetTokens
                .Where(x =>
                    x.UserId == user.Id
                    && x.UsedAtUtc == null)
                .ToListAsync(ct);

            foreach (var token in resetTokens)
            {
                token.UsedAtUtc = nowUtc;
            }
        }

        // Revoke existing sessions and increment the token version.
        await ctx.RevokeAllSessionsAsync(
            user,
            nowUtc,
            ct);

        // Persist the account status and session changes together.
        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}