namespace Market.Application.Abstractions;

/// <summary>
/// Provides road route calculations between geographical locations.
/// </summary>
public interface IRoutingService
{
    bool IsEnabled { get; }

    Task<RoutingResult> CalculateRouteAsync(
        GeoCoordinate origin,
        GeoCoordinate destination,
        CancellationToken ct = default);
}

/// <summary>
/// Represents a geographical location.
/// </summary>
public sealed record GeoCoordinate(
    decimal Latitude,
    decimal Longitude);

/// <summary>
/// Represents a route calculated by an external routing provider.
/// </summary>
public sealed record RoutingResult(
    decimal DistanceKm,
    double DurationSeconds,
    IReadOnlyList<GeoCoordinate> Geometry);