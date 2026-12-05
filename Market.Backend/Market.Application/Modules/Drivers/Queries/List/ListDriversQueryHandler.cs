namespace Market.Application.Modules.Drivers.Queries.List;

public sealed class ListDriversQueryHandler(IAppDbContext ctx)
    : IRequestHandler<ListDriversQuery, PageResult<ListDriversQueryDto>>
{
    public async Task<PageResult<ListDriversQueryDto>> Handle(
        ListDriversQuery request,
        CancellationToken ct)
    {
        // Start a read-only query.
        var query = ctx.Drivers
            .AsNoTracking()
            .Where(x => !x.IsDeleted);

        // Apply the search filter.
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search
                .Trim()
                .ToLowerInvariant();

            query = query.Where(x =>
                x.FirstName.ToLower().Contains(search) ||

                x.LastName.ToLower().Contains(search) ||

                (x.FirstName + " " + x.LastName)
                    .ToLower().Contains(search) ||

                (x.PhoneNumber != null &&
                    x.PhoneNumber.ToLower().Contains(search)) ||

                (x.DrivingLicenseNumber != null &&
                    x.DrivingLicenseNumber.ToLower().Contains(search)));
        }

        // Filter by driver status.
        if (request.IsEnabled.HasValue)
        {
            query = query.Where(x =>
                x.IsEnabled == request.IsEnabled.Value);
        }

        // Filter by user account association.
        if (request.HasUserAccount.HasValue)
        {
            query = query.Where(x =>
                x.UserId.HasValue == request.HasUserAccount.Value);
        }

        // Sort and project entities into DTOs.
        var projectedQuery = query
            .OrderBy(x => x.LastName)
            .ThenBy(x => x.FirstName)
            .ThenBy(x => x.Id)
            .Select(x => new ListDriversQueryDto
            {
                Id = x.Id,
                FirstName = x.FirstName,
                LastName = x.LastName,
                PhoneNumber = x.PhoneNumber,
                DrivingLicenseNumber = x.DrivingLicenseNumber,
                IsEnabled = x.IsEnabled,
                HasUserAccount = x.UserId.HasValue
            });

        // Execute the query with server-side pagination.
        return await PageResult<ListDriversQueryDto>
            .FromQueryableAsync(
                projectedQuery,
                request.Paging,
                ct);
    }
}