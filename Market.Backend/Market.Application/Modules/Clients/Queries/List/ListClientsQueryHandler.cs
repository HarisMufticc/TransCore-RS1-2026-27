namespace Market.Application.Modules.Clients.Queries.List;

public sealed class ListClientsQueryHandler(IAppDbContext ctx)
    : IRequestHandler<ListClientsQuery, PageResult<ListClientsQueryDto>>
{
    public async Task<PageResult<ListClientsQueryDto>> Handle(
        ListClientsQuery request,
        CancellationToken ct)
    {
        // Start a read-only query.
        var query = ctx.Clients.AsNoTracking();

        // Apply the search filter.
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToLower();

            query = query.Where(x =>
                x.Name.ToLower().Contains(search) ||
                (x.TaxNumber != null &&
                    x.TaxNumber.ToLower().Contains(search)) ||
                (x.ContactPerson != null &&
                    x.ContactPerson.ToLower().Contains(search)) ||
                (x.Email != null &&
                    x.Email.ToLower().Contains(search)));
        }

        // Filter by city.
        if (!string.IsNullOrWhiteSpace(request.City))
        {
            var city = request.City.Trim().ToLower();

            query = query.Where(x =>
                x.City != null &&
                x.City.ToLower() == city);
        }

        // Filter by country.
        if (!string.IsNullOrWhiteSpace(request.Country))
        {
            var country = request.Country.Trim().ToLower();

            query = query.Where(x =>
                x.Country != null &&
                x.Country.ToLower() == country);
        }

        // Break ties by ID before paging, including rows with missing contact data.
        var column = ListClientsQuery.SortColumns[request.SortBy];
        var ordered = request.SortDirection.Equals("desc", StringComparison.OrdinalIgnoreCase)
            ? query.OrderByDescending(column)
            : query.OrderBy(column);

        var projectedQuery = ordered
            .ThenBy(x => x.Id)
            .Select(x => new ListClientsQueryDto
            {
                Id = x.Id,
                Name = x.Name,
                TaxNumber = x.TaxNumber,
                ContactPerson = x.ContactPerson,
                Email = x.Email,
                PhoneNumber = x.PhoneNumber,
                City = x.City,
                Country = x.Country
            });

        // Execute the query with server-side pagination.
        return await PageResult<ListClientsQueryDto>
            .FromQueryableAsync(projectedQuery, request.Paging, ct);
    }
}
