namespace Market.Application.Modules.Drivers.Queries.GetById;

public sealed class GetDriverByIdQueryDto
{
    public int Id { get; init; }

    public string FirstName { get; init; } = string.Empty;

    public string LastName { get; init; } = string.Empty;

    public string? PhoneNumber { get; init; }

    public string? DrivingLicenseNumber { get; init; }

    public bool IsEnabled { get; init; }

    public bool HasUserAccount { get; init; }
}