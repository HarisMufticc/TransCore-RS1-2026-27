using Market.Domain.Entities.Transport;
using Market.Domain.Enums;

namespace Market.Application.Modules.DriverTransports.Common;

public static class DriverTransportAccessRules
{
    public static async Task<int> GetActiveDriverIdAsync(
        IAppDbContext ctx,
        IAppCurrentUser currentUser,
        CancellationToken ct)
    {
        // Resolve the authenticated user.
        var userId = currentUser.UserId
            ?? throw new MarketUnauthorizedException(
                "Korisnik nije autentifikovan.");

        // Verify the user's role.
        if (!currentUser.IsDriver)
        {
            throw new MarketForbiddenException(
                "Nemate ovlaštenje za pristup transportima vozača.");
        }

        // Resolve the active driver profile.
        var driverId = await ctx.Drivers
            .AsNoTracking()
            .Where(x =>
                x.UserId == userId &&
                x.IsEnabled &&
                !x.IsDeleted)
            .Select(x => (int?)x.Id)
            .SingleOrDefaultAsync(ct);

        return driverId
            ?? throw new MarketForbiddenException(
                "Nemate aktivan povezan vozački profil.");
    }

    public static IQueryable<TransportOrderEntity> GetAccessibleOrders(
        IAppDbContext ctx,
        int driverId)
    {
        // Restrict access to the driver's own transport orders.
        return ctx.TransportOrders.Where(x =>
            !x.IsDeleted &&
            x.DriverId == driverId &&
            (
                x.Status == TransportOrderStatus.Assigned ||
                x.Status == TransportOrderStatus.InProgress ||
                x.Status == TransportOrderStatus.Completed ||
                x.Status == TransportOrderStatus.Closed ||
                x.Status == TransportOrderStatus.Cancelled
            ));
    }
}