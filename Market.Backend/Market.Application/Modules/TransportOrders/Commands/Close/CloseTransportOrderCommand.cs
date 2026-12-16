namespace Market.Application.Modules.TransportOrders.Commands.Close;

public sealed class CloseTransportOrderCommand : IRequest
{
    public int Id { get; init; }
}
