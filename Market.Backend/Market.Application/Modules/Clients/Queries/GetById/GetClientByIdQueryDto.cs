namespace Market.Application.Modules.Clients.Queries.GetById;

public sealed class GetClientByIdQueryDto
{
    public int Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public string? TaxNumber { get; init; }

    public string? ContactPerson { get; init; }

    public string? Email { get; init; }

    public string? PhoneNumber { get; init; }

    public string? Address { get; init; }

    public string? City { get; init; }

    public string? Country { get; init; }
}