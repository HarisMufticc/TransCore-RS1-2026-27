namespace Market.Application.Modules.Drivers.Queries.List;

public sealed class ListDriversQueryDto
{
    public int Id { get; init; }

    public string FirstName { get; init; } = string.Empty;

    public string LastName { get; init; } = string.Empty;

    public string? PhoneNumber { get; init; }

    public string? DrivingLicenseNumber { get; init; }

    public bool IsEnabled { get; init; }

    public bool HasUserAccount { get; init; }
}