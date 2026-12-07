namespace Market.Application.Modules.Vehicles.Queries.List;

public sealed class ListVehiclesQueryHandler(IAppDbContext ctx, TimeProvider timeProvider)
    : IRequestHandler<ListVehiclesQuery, PageResult<ListVehiclesQueryDto>>
{
    public async Task<PageResult<ListVehiclesQueryDto>> Handle(ListVehiclesQuery request, CancellationToken ct)
    {
        // Resolve Sarajevo's calendar date once; registration remains valid through today.
        var timeZone = TimeZoneInfo.FindSystemTimeZoneById(
            OperatingSystem.IsWindows() ? "Central European Standard Time" : "Europe/Sarajevo");
        var today = DateOnly.FromDateTime(
            TimeZoneInfo.ConvertTime(timeProvider.GetUtcNow(), timeZone).DateTime);

        var query = ctx.Vehicles.AsNoTracking().Where(x => !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToLowerInvariant();
            query = query.Where(x =>
                x.RegistrationPlate.ToLower().Contains(search) ||
                x.Brand.ToLower().Contains(search) ||
                x.Model.ToLower().Contains(search) ||
                (x.Brand + " " + x.Model).ToLower().Contains(search));
        }

        if (request.IsEnabled.HasValue)
            query = query.Where(x => x.IsEnabled == request.IsEnabled.Value);

        if (request.IsRegistrationExpired.HasValue)
        {
            query = request.IsRegistrationExpired.Value
                ? query.Where(x => x.RegistrationExpiryDate < today)
                : query.Where(x => x.RegistrationExpiryDate >= today);
        }

        var projectedQuery = query
            .OrderBy(x => x.RegistrationPlate)
            .ThenBy(x => x.Id)
            .Select(x => new ListVehiclesQueryDto
            {
                Id = x.Id,
                RegistrationPlate = x.RegistrationPlate,
                Brand = x.Brand,
                Model = x.Model,
                RegistrationExpiryDate = x.RegistrationExpiryDate,
                IsEnabled = x.IsEnabled,
                IsRegistrationExpired = x.RegistrationExpiryDate < today
            });

        return await PageResult<ListVehiclesQueryDto>.FromQueryableAsync(projectedQuery, request.Paging, ct);
    }
}
