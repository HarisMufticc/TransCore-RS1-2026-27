namespace Market.Application.Modules.Drivers.Commands.Update;

public sealed class UpdateDriverCommand : IRequest
{
    [JsonIgnore]
    public int Id { get; set; }

    public string FirstName { get; init; } = string.Empty;

    public string LastName { get; init; } = string.Empty;

    public string? PhoneNumber { get; init; }

    public string? DrivingLicenseNumber { get; init; }

    [JsonRequired]
    public bool IsEnabled { get; init; }
}
