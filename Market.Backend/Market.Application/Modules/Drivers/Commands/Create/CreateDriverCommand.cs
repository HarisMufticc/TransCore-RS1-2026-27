namespace Market.Application.Modules.Drivers.Commands.Create;

/// <summary>
/// Represents a request to create a new driver profile.
/// </summary>
public sealed class CreateDriverCommand : IRequest<int>
{
    public string FirstName { get; init; } = string.Empty;

    public string LastName { get; init; } = string.Empty;

    public string? PhoneNumber { get; init; }

    public string? DrivingLicenseNumber { get; init; }
}