using System.Text.Json.Serialization;

namespace Market.Application.Modules.Users.Commands.Update;

/// <summary>
/// Updates the basic personal information of an existing employee.
/// </summary>
public sealed class UpdateUserCommand : IRequest<Unit>
{
    // The identifier is supplied through the endpoint route.
    [JsonIgnore]
    public int Id { get; set; }

    public string Firstname { get; init; } = string.Empty;

    public string Lastname { get; init; } = string.Empty;

    public string Email { get; init; } = string.Empty;

    public string? Address { get; init; }

    public string? City { get; init; }
}