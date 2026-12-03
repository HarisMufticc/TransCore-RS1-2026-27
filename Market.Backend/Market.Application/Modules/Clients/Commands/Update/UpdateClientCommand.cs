namespace Market.Application.Modules.Clients.Commands.Update;

public sealed class UpdateClientCommand : IRequest
{
    [JsonIgnore]
    public int Id { get; set; }

    public string Name { get; init; } = string.Empty;

    public string? TaxNumber { get; init; }

    public string? ContactPerson { get; init; }

    public string? Email { get; init; }

    public string? PhoneNumber { get; init; }

    public string? Address { get; init; }

    public string? City { get; init; }

    public string? Country { get; init; }
}