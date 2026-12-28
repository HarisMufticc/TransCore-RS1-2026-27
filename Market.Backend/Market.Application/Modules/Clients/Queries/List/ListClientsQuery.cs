namespace Market.Application.Modules.Clients.Queries.List;

using Market.Domain.Entities.Transport;
using System.Linq.Expressions;

public sealed class ListClientsQuery
    : BasePagedQuery<ListClientsQueryDto>
{
    public string? Search { get; init; }

    public string? City { get; init; }

    public string? Country { get; init; }

    public string SortBy { get; init; } = "name";

    public string SortDirection { get; init; } = "asc";

    internal static readonly IReadOnlyDictionary<string, Expression<Func<ClientEntity, string?>>> SortColumns =
        new Dictionary<string, Expression<Func<ClientEntity, string?>>>(StringComparer.OrdinalIgnoreCase)
        {
            ["name"] = x => x.Name,
            ["taxNumber"] = x => x.TaxNumber,
            ["contactPerson"] = x => x.ContactPerson,
            ["email"] = x => x.Email,
            ["phoneNumber"] = x => x.PhoneNumber,
            ["city"] = x => x.City,
            ["country"] = x => x.Country
        };
}
