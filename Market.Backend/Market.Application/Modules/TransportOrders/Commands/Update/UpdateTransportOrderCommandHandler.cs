using Market.Domain.Entities.Transport;
using Market.Domain.Enums;

namespace Market.Application.Modules.TransportOrders.Commands.Update;

public sealed class UpdateTransportOrderCommandHandler(IAppDbContext ctx, IRoutingService routingService)
    : IRequestHandler<UpdateTransportOrderCommand>
{
    public async Task Handle(UpdateTransportOrderCommand request, CancellationToken ct)
    {
        var order = await ctx.TransportOrders
            .FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDeleted, ct)
            ?? throw new MarketNotFoundException("Transportni nalog nije pronađen.");

        if (order.Status != TransportOrderStatus.Draft)
            throw new MarketConflictException("Moguće je uređivati samo nacrt transportnog naloga.");

        if (!await ctx.Clients.AnyAsync(x => x.Id == request.ClientId && !x.IsDeleted, ct))
            throw new MarketNotFoundException("Odabrani klijent nije pronađen.");

        var cargoDescription = request.CargoDescription.Trim();
        var loadingAddress = request.LoadingAddress.Trim();
        var unloadingAddress = request.UnloadingAddress.Trim();
        var notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim();
        var loadingLatitude = NormalizeCoordinate(request.LoadingLatitude);
        var loadingLongitude = NormalizeCoordinate(request.LoadingLongitude);
        var unloadingLatitude = NormalizeCoordinate(request.UnloadingLatitude);
        var unloadingLongitude = NormalizeCoordinate(request.UnloadingLongitude);

        // An edited address requires a new marker unless its coordinates also changed.
        if (order.LoadingAddress != loadingAddress &&
            order.LoadingLatitude == loadingLatitude && order.LoadingLongitude == loadingLongitude)
        {
            loadingLatitude = null;
            loadingLongitude = null;
        }
        if (order.UnloadingAddress != unloadingAddress &&
            order.UnloadingLatitude == unloadingLatitude && order.UnloadingLongitude == unloadingLongitude)
        {
            unloadingLatitude = null;
            unloadingLongitude = null;
        }

        // Invalidate the cached distance only when the normalized route changes.
        if (order.LoadingAddress != loadingAddress || order.UnloadingAddress != unloadingAddress ||
            order.LoadingLatitude != loadingLatitude || order.LoadingLongitude != loadingLongitude ||
            order.UnloadingLatitude != unloadingLatitude || order.UnloadingLongitude != unloadingLongitude)
        {
            order.RouteDistanceKm = null;
        }

        order.ClientId = request.ClientId;
        order.CargoDescription = cargoDescription;
        order.LoadingAddress = loadingAddress;
        order.UnloadingAddress = unloadingAddress;
        order.LoadingLatitude = loadingLatitude;
        order.LoadingLongitude = loadingLongitude;
        order.UnloadingLatitude = unloadingLatitude;
        order.UnloadingLongitude = unloadingLongitude;
        order.PlannedStartAtUtc = request.PlannedStartAtUtc;
        order.PlannedEndAtUtc = request.PlannedEndAtUtc;
        order.AgreedPrice = request.AgreedPrice!.Value;
        order.Notes = notes;

        if (!loadingLatitude.HasValue || !loadingLongitude.HasValue ||
            !unloadingLatitude.HasValue || !unloadingLongitude.HasValue)
            order.RouteDistanceKm = null;

        if (order.RouteDistanceKm is null && routingService.IsEnabled && order.LoadingLatitude.HasValue &&
            order.LoadingLongitude.HasValue && order.UnloadingLatitude.HasValue &&
            order.UnloadingLongitude.HasValue)
        {
            try
            {
                var route = await routingService.CalculateRouteAsync(
                    new GeoCoordinate(order.LoadingLatitude.Value, order.LoadingLongitude.Value),
                    new GeoCoordinate(order.UnloadingLatitude.Value, order.UnloadingLongitude.Value), ct);
                order.RouteDistanceKm = route.DistanceKm;
            }
            catch (MarketBusinessRuleException ex) when (ex.Code is
                "routing.provider.disabled" or "routing.provider.unavailable" or "routing.provider.timeout" or
                "routing.provider.unauthorized" or "routing.provider.rateLimit" or "routing.response.invalid" or
                "routing.route.unavailable" or "routing.request.invalid")
            {
                // A routing failure must not prevent saving a valid draft.
                order.RouteDistanceKm = null;
            }
        }
        ct.ThrowIfCancellationRequested();

        await ctx.SaveChangesAsync(ct);
    }

    private static decimal? NormalizeCoordinate(decimal? value)
        => value.HasValue
            ? Math.Round(value.Value, TransportOrderEntity.Constraints.CoordinateScale,
                MidpointRounding.AwayFromZero)
            : null;
}
