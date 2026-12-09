using Market.Domain.Entities.Transport;

namespace Market.Application.Modules.TransportOrders.Queries.CalculateRoute;

public sealed class CalculateTransportRouteQueryHandler(
    IRoutingService routingService)
    : IRequestHandler<
        CalculateTransportRouteQuery,
        CalculateTransportRouteQueryDto>
{
    public async Task<CalculateTransportRouteQueryDto> Handle(
        CalculateTransportRouteQuery request,
        CancellationToken ct)
    {
        // Ensure the routing provider is enabled.
        if (!routingService.IsEnabled)
        {
            throw new MarketBusinessRuleException(
                "routing.provider.disabled",
                "Servis za izračun rute nije konfigurisan ili je isključen.");
        }

        // Normalize coordinates before route calculation.
        var origin = new GeoCoordinate(
            NormalizeCoordinate(request.LoadingLatitude!.Value),
            NormalizeCoordinate(request.LoadingLongitude!.Value));

        var destination = new GeoCoordinate(
            NormalizeCoordinate(request.UnloadingLatitude!.Value),
            NormalizeCoordinate(request.UnloadingLongitude!.Value));

        // Calculate the road route.
        var route = await routingService.CalculateRouteAsync(
            origin,
            destination,
            ct);

        // Map the provider-independent result to the query DTO.
        return new CalculateTransportRouteQueryDto
        {
            DistanceKm = route.DistanceKm,
            DurationSeconds = route.DurationSeconds,
            Geometry = route.Geometry
        };
    }

    private static decimal NormalizeCoordinate(decimal value)
    {
        return Math.Round(
            value,
            TransportOrderEntity.Constraints.CoordinateScale,
            MidpointRounding.AwayFromZero);
    }
}