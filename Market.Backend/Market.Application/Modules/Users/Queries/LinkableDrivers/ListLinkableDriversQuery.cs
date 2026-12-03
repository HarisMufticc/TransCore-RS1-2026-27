namespace Market.Application.Modules.Users.Queries.LinkableDrivers;

/// <summary>
/// Retrieves active driver profiles that are not linked
/// to an existing user account.
/// </summary>
public sealed class ListLinkableDriversQuery
    : IRequest<List<ListLinkableDriversQueryDto>>
{
}