using Market.Application.Modules.DriverTransports.Common;
using Market.Application.Modules.TransportOrders.Queries.CalculateRoute;

namespace Market.Application.Modules.DriverTransports.Queries.GetRoute;

public sealed class GetDriverTransportRouteQueryHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser,
    IRoutingService routingService)
    : IRequestHandler<GetDriverTransportRouteQuery, CalculateTransportRouteQueryDto>
{
    public async Task<CalculateTransportRouteQueryDto> Handle(
        GetDriverTransportRouteQuery request,
        CancellationToken ct)
    {
        var driverId = await DriverTransportAccessRules.GetActiveDriverIdAsync(ctx, currentUser, ct);
        var order = await DriverTransportAccessRules.GetAccessibleOrders(ctx, driverId)
            .Where(x => x.Id == request.Id)
            .Select(x => new
            {
                x.LoadingLatitude, x.LoadingLongitude,
                x.UnloadingLatitude, x.UnloadingLongitude
            })
            .SingleOrDefaultAsync(ct)
            ?? throw new MarketNotFoundException("Transportni nalog nije pronađen.");

        if (order.LoadingLatitude is not decimal fromLat ||
            order.LoadingLongitude is not decimal fromLon ||
            order.UnloadingLatitude is not decimal toLat ||
            order.UnloadingLongitude is not decimal toLon)
        {
            throw new MarketBusinessRuleException(
                "routing.coordinates.missing", "Za prikaz rute nedostaju koordinate utovara ili istovara.");
        }

        if (!routingService.IsEnabled)
        {
            throw new MarketBusinessRuleException(
                "routing.provider.disabled", "Servis za izračun rute nije dostupan.");
        }

        var route = await routingService.CalculateRouteAsync(
            new GeoCoordinate(fromLat, fromLon),
            new GeoCoordinate(toLat, toLon), ct);

        return new CalculateTransportRouteQueryDto
        {
            DistanceKm = route.DistanceKm,
            DurationSeconds = route.DurationSeconds,
            Geometry = route.Geometry
        };
    }
}
