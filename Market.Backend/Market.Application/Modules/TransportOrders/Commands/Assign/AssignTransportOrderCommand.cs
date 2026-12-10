namespace Market.Application.Modules.TransportOrders.Commands.Assign;

public sealed class AssignTransportOrderCommand : IRequest
{
    [JsonIgnore]
    public int Id { get; set; }

    public int DriverId { get; init; }

    public int VehicleId { get; init; }
}