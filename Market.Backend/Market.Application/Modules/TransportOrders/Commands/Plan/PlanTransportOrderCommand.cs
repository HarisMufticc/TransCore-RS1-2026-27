namespace Market.Application.Modules.TransportOrders.Commands.Plan;

public sealed class PlanTransportOrderCommand : IRequest
{
    public int Id { get; init; }
}