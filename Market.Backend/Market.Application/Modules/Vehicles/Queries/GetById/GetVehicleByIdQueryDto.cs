namespace Market.Application.Modules.Vehicles.Queries.GetById;

public sealed class GetVehicleByIdQueryDto
{
    public int Id { get; init; }

    public string RegistrationPlate { get; init; } = string.Empty;

    public string Brand { get; init; } = string.Empty;

    public string Model { get; init; } = string.Empty;

    public DateOnly RegistrationExpiryDate { get; init; }

    public bool IsEnabled { get; init; }

    public bool IsRegistrationExpired { get; init; }
}
