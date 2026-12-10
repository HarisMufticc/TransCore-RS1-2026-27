using Market.Application.Modules.Auth.Common;
using Market.Application.Modules.Users.Common;
using Market.Domain.Enums;

namespace Market.Application.Modules.Users.Commands.LinkDriver;

/// <summary>
/// Manages the association between a user account
/// and a driver profile while preserving business consistency.
/// </summary>
public sealed class LinkDriverCommandHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser,
    TimeProvider timeProvider,
    ITransactionService transactionService)
    : IRequestHandler<LinkDriverCommand, Unit>
{
    public async Task<Unit> Handle(
        LinkDriverCommand request,
        CancellationToken ct)
    {
        await transactionService.ExecuteSerializableAsync(
            token => ExecuteAsync(request, token), ct);
        return Unit.Value;
    }

    private async Task<Unit> ExecuteAsync(
        LinkDriverCommand request, CancellationToken ct)
    {
        // Ensure that only an active owner can manage driver associations.
        await UserManagementRules.EnsureOwnerAsync(
            ctx,
            currentUser,
            ct);

        // Retrieve the employee and protect the owner account.
        var user = await UserManagementRules.GetEmployeeAsync(
            ctx,
            request.Id,
            ct);

        // Only accounts with the Driver role can have a driver profile.
        if (user.Role != UserRole.Driver)
        {
            throw new MarketConflictException(
                "Samo korisnik s ulogom vozača može imati povezan vozački profil.");
        }

        // Retrieve the existing driver association,
        // including records hidden by global query filters.
        var currentDriver = await ctx.Drivers
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(
                x => x.UserId == user.Id,
                ct);

        // Handle the unlink operation.
        if (!request.DriverId.HasValue)
        {
            // No changes are required if no association exists.
            if (currentDriver is null)
            {
                return Unit.Value;
            }

            // Prevent unlinking a driver with unfinished transport orders.
            await UserManagementRules
                .EnsureDriverCanBeUnlinkedAsync(
                    ctx,
                    currentDriver.Id,
                    ct);

            // Remove the association without deleting the driver profile.
            currentDriver.UserId = null;
        }
        else
        {
            // Retrieve the requested active driver profile.
            var targetDriver = await ctx.Drivers
                .FirstOrDefaultAsync(x =>
                    x.Id == request.DriverId.Value
                    && x.IsEnabled
                    && !x.IsDeleted,
                    ct)
                ?? throw new MarketNotFoundException(
                    "Aktivni vozački profil nije pronađen.");

            // Prevent linking a driver profile that belongs
            // to another user account.
            if (targetDriver.UserId.HasValue
                && targetDriver.UserId != user.Id)
            {
                throw new MarketConflictException(
                    "Vozački profil je već povezan s drugim korisničkim računom.");
            }

            // Avoid unnecessary changes when the association already exists.
            if (currentDriver?.Id == targetDriver.Id)
            {
                return Unit.Value;
            }

            // Require explicit unlinking before assigning a different profile.
            if (currentDriver is not null)
            {
                throw new MarketConflictException(
                    "Prvo odvojite postojeći vozački profil.");
            }

            // Associate the driver profile with the user account.
            targetDriver.UserId = user.Id;
        }

        // Retrieve the current UTC time.
        var nowUtc = timeProvider
            .GetUtcNow()
            .UtcDateTime;

        // Revoke existing sessions because the user's access
        // to driver-related business data has changed.
        await ctx.RevokeAllSessionsAsync(
            user,
            nowUtc,
            ct);

        // Persist the association and session changes together.
        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}