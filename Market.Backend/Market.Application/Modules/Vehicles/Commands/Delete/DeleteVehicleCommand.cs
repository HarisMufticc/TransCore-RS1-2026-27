namespace Market.Application.Modules.Vehicles.Commands.Delete;

public sealed class DeleteVehicleCommand : IRequest<Unit>
{
    public int Id { get; init; }
}
