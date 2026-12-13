using Market.Application.Modules.TransportOrders.Queries.CalculateRoute;

namespace Market.Application.Modules.DriverTransports.Queries.GetRoute;

public sealed class GetDriverTransportRouteQuery : IRequest<CalculateTransportRouteQueryDto>
{
    public int Id { get; init; }
}
