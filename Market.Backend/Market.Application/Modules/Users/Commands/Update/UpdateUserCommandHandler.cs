using Market.Application.Modules.Auth.Common;
using Market.Application.Modules.Users.Common;

namespace Market.Application.Modules.Users.Commands.Update;

/// <summary>
/// Updates employee information and invalidates existing sessions
/// when the authentication email address changes.
/// </summary>
public sealed class UpdateUserCommandHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser,
    TimeProvider timeProvider)
    : IRequestHandler<UpdateUserCommand, Unit>
{
    public async Task<Unit> Handle(
        UpdateUserCommand request,
        CancellationToken ct)
    {
        // Ensure that only an active owner can manage employee accounts.
        await UserManagementRules.EnsureOwnerAsync(
            ctx,
            currentUser,
            ct);

        // Retrieve the existing employee as a tracked entity.
        var user = await UserManagementRules.GetEmployeeAsync(
            ctx,
            request.Id,
            ct);

        // Normalize the new email address.
        var email = request.Email
            .Trim()
            .ToLowerInvariant();

        // Ensure email uniqueness while excluding the current account.
        await UserManagementRules.EnsureEmailAvailableAsync(
            ctx,
            email,
            user.Id,
            ct);

        // Determine whether the authentication email has changed.
        var emailChanged = !string.Equals(
            user.Email,
            email,
            StringComparison.OrdinalIgnoreCase);

        // Update the employee's basic personal information.
        user.Firstname = request.Firstname.Trim();

        user.Lastname = request.Lastname.Trim();

        user.Email = email;

        user.Address = string.IsNullOrWhiteSpace(request.Address)
            ? null
            : request.Address.Trim();

        user.City = string.IsNullOrWhiteSpace(request.City)
            ? null
            : request.City.Trim();

        // Invalidate existing authentication credentials
        // when the email address changes.
        if (emailChanged)
        {
            var nowUtc = timeProvider
                .GetUtcNow()
                .UtcDateTime;

            // Retrieve unused password reset tokens.
            var resetTokens = await ctx.PasswordResetTokens
                .Where(x =>
                    x.UserId == user.Id
                    && x.UsedAtUtc == null)
                .ToListAsync(ct);

            // Invalidate password reset links associated with the old email.
            foreach (var token in resetTokens)
            {
                token.UsedAtUtc = nowUtc;
            }

            // Revoke existing sessions and increment the token version.
            await ctx.RevokeAllSessionsAsync(
                user,
                nowUtc,
                ct);
        }

        // Persist all tracked changes in the database.
        await ctx.SaveChangesAsync(ct);

        // Complete the operation without returning additional data.
        return Unit.Value;
    }
}