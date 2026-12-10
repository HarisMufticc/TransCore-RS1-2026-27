using Market.Domain.Entities.Transport;
using Market.Domain.Enums;

namespace Market.Application.Modules.TransportOrders.Commands.Update;

public sealed class UpdateTransportOrderCommandHandler(
    IAppDbContext ctx,
    IRoutingService routingService,
    ITransactionService transactionService)
    : IRequestHandler<UpdateTransportOrderCommand>
{
    public async Task Handle(
        UpdateTransportOrderCommand request,
        CancellationToken ct)
    {
        // Read the original state without tracking.
        var original = await ctx.TransportOrders
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.Id == request.Id &&
                !x.IsDeleted, ct)
            ?? throw new MarketNotFoundException(
                "Transportni nalog nije pronađen.");

        if (original.Status != TransportOrderStatus.Draft)
        {
            throw new MarketConflictException(
                "Moguće je uređivati samo nacrt transportnog naloga.");
        }

        // Validate the selected client.
        if (!await ctx.Clients.AnyAsync(x =>
                x.Id == request.ClientId &&
                !x.IsDeleted, ct))
        {
            throw new MarketNotFoundException(
                "Odabrani klijent nije pronađen.");
        }

        // Prepare the requested values.
        var cargoDescription = request.CargoDescription.Trim();
        var loadingAddress = request.LoadingAddress.Trim();
        var unloadingAddress = request.UnloadingAddress.Trim();

        var notes = string.IsNullOrWhiteSpace(request.Notes)
            ? null
            : request.Notes.Trim();

        var loadingLatitude =
            NormalizeCoordinate(request.LoadingLatitude);

        var loadingLongitude =
            NormalizeCoordinate(request.LoadingLongitude);

        var unloadingLatitude =
            NormalizeCoordinate(request.UnloadingLatitude);

        var unloadingLongitude =
            NormalizeCoordinate(request.UnloadingLongitude);

        var routeDistanceKm = original.RouteDistanceKm;

        // An edited address requires a new marker
        // unless its coordinates also changed.
        if (original.LoadingAddress != loadingAddress &&
            original.LoadingLatitude == loadingLatitude &&
            original.LoadingLongitude == loadingLongitude)
        {
            loadingLatitude = null;
            loadingLongitude = null;
        }

        if (original.UnloadingAddress != unloadingAddress &&
            original.UnloadingLatitude == unloadingLatitude &&
            original.UnloadingLongitude == unloadingLongitude)
        {
            unloadingLatitude = null;
            unloadingLongitude = null;
        }

        // Invalidate the stored distance when the route changes.
        if (original.LoadingAddress != loadingAddress ||
            original.UnloadingAddress != unloadingAddress ||
            original.LoadingLatitude != loadingLatitude ||
            original.LoadingLongitude != loadingLongitude ||
            original.UnloadingLatitude != unloadingLatitude ||
            original.UnloadingLongitude != unloadingLongitude)
        {
            routeDistanceKm = null;
        }

        // A complete route requires both coordinate pairs.
        if (!loadingLatitude.HasValue ||
            !loadingLongitude.HasValue ||
            !unloadingLatitude.HasValue ||
            !unloadingLongitude.HasValue)
        {
            routeDistanceKm = null;
        }

        // Calculate the route outside the database transaction.
        if (routeDistanceKm is null &&
            routingService.IsEnabled &&
            loadingLatitude.HasValue &&
            loadingLongitude.HasValue &&
            unloadingLatitude.HasValue &&
            unloadingLongitude.HasValue)
        {
            try
            {
                var route = await routingService.CalculateRouteAsync(
                    new GeoCoordinate(
                        loadingLatitude.Value,
                        loadingLongitude.Value),
                    new GeoCoordinate(
                        unloadingLatitude.Value,
                        unloadingLongitude.Value),
                    ct);

                routeDistanceKm = route.DistanceKm;
            }
            catch (MarketBusinessRuleException ex) when (ex.Code is
                "routing.provider.disabled" or
                "routing.provider.unavailable" or
                "routing.provider.timeout" or
                "routing.provider.unauthorized" or
                "routing.provider.rateLimit" or
                "routing.response.invalid" or
                "routing.route.unavailable" or
                "routing.request.invalid")
            {
                // A routing failure must not prevent
                // saving a valid draft.
                routeDistanceKm = null;
            }
        }

        ct.ThrowIfCancellationRequested();

        // Protect the final validation and update.
        await transactionService.ExecuteSerializableAsync(
            async token =>
            {
                // Reload the current state with tracking.
                var order = await ctx.TransportOrders
                    .FirstOrDefaultAsync(x =>
                        x.Id == request.Id &&
                        !x.IsDeleted, token)
                    ?? throw new MarketNotFoundException(
                        "Transportni nalog nije pronađen.");

                // Ensure the order is still a draft.
                if (order.Status != TransportOrderStatus.Draft)
                {
                    throw new MarketConflictException(
                        "Transportni nalog više nije u statusu nacrta.");
                }

                // Reject changes based on stale database state.
                if (HasOrderChanged(original, order))
                {
                    throw new MarketConflictException(
                        "Transportni nalog je u međuvremenu izmijenjen. " +
                        "Osvježite podatke i pokušajte ponovo.");
                }

                // Verify the client again inside the transaction.
                if (!await ctx.Clients.AnyAsync(x =>
                        x.Id == request.ClientId &&
                        !x.IsDeleted, token))
                {
                    throw new MarketNotFoundException(
                        "Odabrani klijent nije pronađen.");
                }

                // Apply the prepared values.
                order.ClientId = request.ClientId;
                order.CargoDescription = cargoDescription;
                order.LoadingAddress = loadingAddress;
                order.UnloadingAddress = unloadingAddress;

                order.LoadingLatitude = loadingLatitude;
                order.LoadingLongitude = loadingLongitude;

                order.UnloadingLatitude = unloadingLatitude;
                order.UnloadingLongitude = unloadingLongitude;

                order.RouteDistanceKm = routeDistanceKm;

                order.PlannedStartAtUtc =
                    request.PlannedStartAtUtc;

                order.PlannedEndAtUtc =
                    request.PlannedEndAtUtc;

                order.AgreedPrice = request.AgreedPrice!.Value;
                order.Notes = notes;

                // Persist the changes within the transaction.
                await ctx.SaveChangesAsync(token);
            },
            ct);
    }

    private static bool HasOrderChanged(
        TransportOrderEntity original,
        TransportOrderEntity current)
    {
        return original.ModifiedAtUtc != current.ModifiedAtUtc ||
               original.Status != current.Status ||
               original.ClientId != current.ClientId ||
               original.DriverId != current.DriverId ||
               original.VehicleId != current.VehicleId ||
               original.CargoDescription != current.CargoDescription ||
               original.LoadingAddress != current.LoadingAddress ||
               original.UnloadingAddress != current.UnloadingAddress ||
               original.LoadingLatitude != current.LoadingLatitude ||
               original.LoadingLongitude != current.LoadingLongitude ||
               original.UnloadingLatitude != current.UnloadingLatitude ||
               original.UnloadingLongitude != current.UnloadingLongitude ||
               original.RouteDistanceKm != current.RouteDistanceKm ||
               original.PlannedStartAtUtc != current.PlannedStartAtUtc ||
               original.PlannedEndAtUtc != current.PlannedEndAtUtc ||
               original.AgreedPrice != current.AgreedPrice ||
               original.Notes != current.Notes;
    }

    private static decimal? NormalizeCoordinate(decimal? value)
        => value.HasValue
            ? Math.Round(
                value.Value,
                TransportOrderEntity.Constraints.CoordinateScale,
                MidpointRounding.AwayFromZero)
            : null;
}