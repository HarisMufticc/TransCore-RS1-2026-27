namespace Market.Application.Modules.TransportOrders.Queries.CalculateRoute;

public sealed class CalculateTransportRouteQuery
    : IRequest<CalculateTransportRouteQueryDto>
{
    public decimal? LoadingLatitude { get; init; }

    public decimal? LoadingLongitude { get; init; }

    public decimal? UnloadingLatitude { get; init; }

    public decimal? UnloadingLongitude { get; init; }
}