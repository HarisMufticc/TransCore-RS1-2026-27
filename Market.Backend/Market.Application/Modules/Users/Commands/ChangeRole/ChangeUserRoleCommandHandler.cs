using Market.Application.Modules.Auth.Common;
using Market.Application.Modules.Users.Common;
using Market.Domain.Enums;

namespace Market.Application.Modules.Users.Commands.ChangeRole;

/// <summary>
/// Changes an employee's business role while preserving
/// transport operation consistency and session security.
/// </summary>
public sealed class ChangeUserRoleCommandHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser,
    TimeProvider timeProvider,
    ITransactionService transactionService)
    : IRequestHandler<ChangeUserRoleCommand, Unit>
{
    public async Task<Unit> Handle(
        ChangeUserRoleCommand request,
        CancellationToken ct)
    {
        await transactionService.ExecuteSerializableAsync(
            token => ExecuteAsync(request, token), ct);
        return Unit.Value;
    }

    private async Task<Unit> ExecuteAsync(
        ChangeUserRoleCommand request, CancellationToken ct)
    {
        // Ensure that only an active owner can change employee roles.
        await UserManagementRules.EnsureOwnerAsync(
            ctx,
            currentUser,
            ct);

        // Retrieve the employee and protect the owner account.
        var user = await UserManagementRules.GetEmployeeAsync(
            ctx,
            request.Id,
            ct);

        // Prevent assigning an unsupported or owner role.
        if (request.Role != UserRole.Dispatcher
            && request.Role != UserRole.Driver)
        {
            throw new MarketConflictException(
                "Dozvoljene uloge su dispečer i vozač.");
        }

        // Avoid unnecessary database changes and session revocation
        // when the requested role is already assigned.
        if (user.Role == request.Role)
        {
            return Unit.Value;
        }

        // Remove the driver association when changing
        // an existing driver into a dispatcher.
        if (user.Role == UserRole.Driver)
        {
            // Include filtered records to detect existing associations.
            var driver = await ctx.Drivers
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(
                    x => x.UserId == user.Id,
                    ct);

            if (driver is not null)
            {
                // Prevent unlinking a driver with unfinished orders.
                await UserManagementRules
                    .EnsureDriverCanBeUnlinkedAsync(
                        ctx,
                        driver.Id,
                        ct);

                // Remove the account association without deleting
                // the driver profile or its transport history.
                driver.UserId = null;
            }
        }

        // Assign the new business role.
        user.Role = request.Role;

        // Retrieve the current UTC time.
        var nowUtc = timeProvider
            .GetUtcNow()
            .UtcDateTime;

        // Revoke previous sessions because their permissions are outdated.
        await ctx.RevokeAllSessionsAsync(
            user,
            nowUtc,
            ct);

        // Persist the role change, driver association
        // and session changes together.
        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}