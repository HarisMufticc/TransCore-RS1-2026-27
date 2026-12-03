using System.Text.Json.Serialization;

namespace Market.Application.Modules.Users.Commands.LinkDriver;

/// <summary>
/// Links or unlinks a driver profile from an employee account.
/// </summary>
public sealed class LinkDriverCommand : IRequest<Unit>
{
    // User account identifier supplied through the endpoint route.
    [JsonIgnore]
    public int Id { get; set; }

    // A driver identifier creates an association.
    // A null value removes the existing association.
    public required int? DriverId { get; init; }
}