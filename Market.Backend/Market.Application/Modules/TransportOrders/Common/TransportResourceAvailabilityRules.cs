using Market.Domain.Enums;

namespace Market.Application.Modules.TransportOrders.Common;

public static class TransportResourceAvailabilityRules
{
    /// <summary>
    /// Checks active reservations for a validated transport interval.
    /// The caller must keep this check and the write in the same serializable transaction.
    /// </summary>
    public static async Task EnsureResourcesAvailableAsync(
        IAppDbContext ctx,
        int excludedOrderId,
        int driverId,
        int vehicleId,
        DateTime plannedStartAtUtc,
        DateTime plannedEndAtUtc,
        CancellationToken ct)
    {
        // Find overlapping active transport orders.
        var overlappingOrders = ctx.TransportOrders
            .Where(x =>
                x.Id != excludedOrderId &&
                !x.IsDeleted &&
                (
                    x.Status == TransportOrderStatus.Assigned ||
                    x.Status == TransportOrderStatus.InProgress
                ) &&
                x.PlannedStartAtUtc < plannedEndAtUtc &&
                x.PlannedEndAtUtc > plannedStartAtUtc);

        // Verify driver availability.
        var driverIsBusy = await overlappingOrders
            .AnyAsync(x => x.DriverId == driverId, ct);

        if (driverIsBusy)
        {
            throw new MarketConflictException(
                "Odabrani vozač je zauzet u planiranom periodu.");
        }

        // Verify vehicle availability.
        var vehicleIsBusy = await overlappingOrders
            .AnyAsync(x => x.VehicleId == vehicleId, ct);

        if (vehicleIsBusy)
        {
            throw new MarketConflictException(
                "Odabrano vozilo je zauzeto u planiranom periodu.");
        }
    }
}
