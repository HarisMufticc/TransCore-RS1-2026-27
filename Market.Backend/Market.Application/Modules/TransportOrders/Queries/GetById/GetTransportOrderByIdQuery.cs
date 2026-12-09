namespace Market.Application.Modules.TransportOrders.Queries.GetById;

public sealed class GetTransportOrderByIdQuery : IRequest<GetTransportOrderByIdQueryDto>
{
    public int Id { get; init; }
}
