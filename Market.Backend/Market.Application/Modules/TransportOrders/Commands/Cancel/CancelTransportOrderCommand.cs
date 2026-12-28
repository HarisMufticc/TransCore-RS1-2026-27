namespace Market.Application.Modules.TransportOrders.Commands.Cancel;

public sealed class CancelTransportOrderCommand : IRequest
{
    public int Id { get; init; }
}
