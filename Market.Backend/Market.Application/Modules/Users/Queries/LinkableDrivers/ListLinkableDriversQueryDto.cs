namespace Market.Application.Modules.Users.Queries.LinkableDrivers;

/// <summary>
/// Represents a driver profile available for account association.
/// </summary>
public sealed class ListLinkableDriversQueryDto
{
    public int Id { get; init; }

    // Display name used in the driver selection list.
    public string FullName { get; init; } = string.Empty;
}