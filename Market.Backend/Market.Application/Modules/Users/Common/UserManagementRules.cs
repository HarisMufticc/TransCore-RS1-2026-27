using Market.Domain.Enums;

namespace Market.Application.Modules.Users.Common;

/// <summary>
/// Contains shared business rules for user account management.
/// </summary>
internal static class UserManagementRules
{
    /// <summary>
    /// Ensures that the operation is performed by an active owner.
    /// </summary>
    public static async Task EnsureOwnerAsync(
        IAppDbContext ctx,
        IAppCurrentUser currentUser,
        CancellationToken ct)
    {
        // Ensure that the current user is authenticated.
        if (!currentUser.IsAuthenticated ||
            currentUser.UserId is not int userId)
        {
            throw new MarketUnauthorizedException(
                "Korisnik nije prijavljen.");
        }

        // Verify the user's current role and account status in the database.
        var isOwner = await ctx.Users
            .AsNoTracking()
            .AnyAsync(x =>
                x.Id == userId
                && x.Role == UserRole.Owner
                && x.IsEnabled
                && !x.IsDeleted,
                ct);

        // Only an active owner can manage employee accounts.
        if (!isOwner)
        {
            throw new MarketForbiddenException(
                "Samo vlasnik može upravljati korisničkim računima.");
        }
    }

    /// <summary>
    /// Retrieves an employee account that can be managed by the owner.
    /// </summary>
    public static async Task<MarketUserEntity> GetEmployeeAsync(
        IAppDbContext ctx,
        int userId,
        CancellationToken ct)
    {
        // Retrieve the tracked entity because it may be modified later.
        var user = await ctx.Users
            .FirstOrDefaultAsync(x =>
                x.Id == userId
                && !x.IsDeleted,
                ct)
            ?? throw new MarketNotFoundException(
                "Korisnik nije pronađen.");

        // Protect owner accounts and accounts without a valid employee role.
        if (user.Role != UserRole.Dispatcher
            && user.Role != UserRole.Driver)
        {
            throw new MarketConflictException(
                "Dozvoljeno je upravljanje samo računima zaposlenika.");
        }

        return user;
    }

    /// <summary>
    /// Ensures that the supplied email address is not already in use.
    /// </summary>
    public static async Task EnsureEmailAvailableAsync(
        IAppDbContext ctx,
        string email,
        int? excludedUserId,
        CancellationToken ct)
    {
        // Normalize the email before checking uniqueness.
        var normalizedEmail = email
            .Trim()
            .ToLowerInvariant();

        // Exclude the current user when updating an existing account.
        var exists = await ctx.Users
            .AnyAsync(x =>
                x.Email.ToLower() == normalizedEmail
                && !x.IsDeleted
                && (!excludedUserId.HasValue
                    || x.Id != excludedUserId.Value),
                ct);

        // Prevent duplicate email addresses.
        if (exists)
        {
            throw new MarketConflictException(
                "Email adresa je već u upotrebi.");
        }
    }

    /// <summary>
    /// Prevents unlinking a driver account while the driver
    /// has unfinished transport responsibilities.
    /// </summary>
    public static async Task EnsureDriverCanBeUnlinkedAsync(
        IAppDbContext ctx,
        int driverId,
        CancellationToken ct)
    {
        // Check for assigned, active or completed but unclosed orders.
        var hasActiveOrders = await ctx.TransportOrders
            .AnyAsync(x =>
                x.DriverId == driverId
                && !x.IsDeleted
                && (
                    x.Status == TransportOrderStatus.Assigned
                    || x.Status == TransportOrderStatus.InProgress
                    || x.Status == TransportOrderStatus.Completed
                ),
                ct);

        // Preserve the continuity of unfinished transport operations.
        if (hasActiveOrders)
        {
            throw new MarketConflictException(
                "Vozač ima nezavršene transportne naloge.");
        }
    }
}