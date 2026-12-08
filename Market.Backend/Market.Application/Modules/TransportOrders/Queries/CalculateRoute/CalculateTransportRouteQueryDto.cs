namespace Market.Application.Modules.TransportOrders.Queries.CalculateRoute;

public sealed class CalculateTransportRouteQueryDto
{
    public decimal DistanceKm { get; init; }

    public double DurationSeconds { get; init; }

    public IReadOnlyList<GeoCoordinate> Geometry { get; init; }
        = Array.Empty<GeoCoordinate>();
}