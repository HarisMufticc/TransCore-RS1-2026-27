namespace Market.Application.Modules.Vehicles.Commands.Create;

public sealed class CreateVehicleCommand : IRequest<int>
{
    public string RegistrationPlate { get; init; } = string.Empty;

    public string Brand { get; init; } = string.Empty;

    public string Model { get; init; } = string.Empty;

    public DateOnly RegistrationExpiryDate { get; init; }
}
