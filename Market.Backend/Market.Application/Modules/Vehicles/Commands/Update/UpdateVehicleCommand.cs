namespace Market.Application.Modules.Vehicles.Commands.Update;

public sealed class UpdateVehicleCommand : IRequest
{
    [JsonIgnore]
    public int Id { get; set; }

    public string RegistrationPlate { get; init; } = string.Empty;

    public string Brand { get; init; } = string.Empty;

    public string Model { get; init; } = string.Empty;

    public DateOnly RegistrationExpiryDate { get; init; }

    [JsonRequired]
    public bool IsEnabled { get; init; }
}
