namespace Market.Application.Modules.Clients.Commands.Create;

/// <summary>
/// Contains the data required to create a new client.
/// </summary>
public sealed class CreateClientCommand : IRequest<int>
{
    public string Name { get; init; } = string.Empty;

    public string? TaxNumber { get; init; }

    public string? ContactPerson { get; init; }

    public string? Email { get; init; }

    public string? PhoneNumber { get; init; }

    public string? Address { get; init; }

    public string? City { get; init; }

    public string? Country { get; init; }
}