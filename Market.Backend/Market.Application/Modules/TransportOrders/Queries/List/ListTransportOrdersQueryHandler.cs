namespace Market.Application.Modules.TransportOrders.Queries.List;

public sealed class ListTransportOrdersQueryHandler(IAppDbContext ctx)
    : IRequestHandler<
        ListTransportOrdersQuery,
        PageResult<ListTransportOrdersQueryDto>>
{
    public async Task<PageResult<ListTransportOrdersQueryDto>> Handle(
        ListTransportOrdersQuery request,
        CancellationToken ct)
    {
        // Keep historical resources visible while
        // explicitly excluding deleted orders.
        var query = ctx.TransportOrders
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => !x.IsDeleted);

        // Search
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToLowerInvariant();

            var isOrderId = int.TryParse(
                search.TrimStart('#'),
                out var orderId);

            query = query.Where(x =>
                (isOrderId && x.Id == orderId) ||
                x.Client.Name.ToLower().Contains(search) ||
                x.CargoDescription.ToLower().Contains(search) ||
                x.LoadingAddress.ToLower().Contains(search) ||
                x.UnloadingAddress.ToLower().Contains(search));
        }

        // Client filter
        if (request.ClientId.HasValue)
        {
            query = query.Where(x =>
                x.ClientId == request.ClientId.Value);
        }

        // Status filter
        if (request.Status.HasValue)
        {
            query = query.Where(x =>
                x.Status == request.Status.Value);
        }

        // Planned start range
        if (request.PlannedFromUtc.HasValue)
        {
            query = query.Where(x =>
                x.PlannedStartAtUtc >= request.PlannedFromUtc.Value);
        }

        if (request.PlannedToUtc.HasValue)
        {
            query = query.Where(x =>
                x.PlannedStartAtUtc < request.PlannedToUtc.Value);
        }

        // Sorting and projection
        var projectedQuery = query
            .OrderByDescending(x => x.CreatedAtUtc)
            .ThenByDescending(x => x.Id)
            .Select(x => new ListTransportOrdersQueryDto
            {
                Id = x.Id,

                ClientId = x.ClientId,
                ClientName = x.Client.Name,

                DriverId = x.DriverId,

                DriverFullName = x.Driver != null
                    ? x.Driver.FirstName + " " + x.Driver.LastName
                    : null,

                VehicleId = x.VehicleId,

                VehicleRegistrationPlate = x.Vehicle != null
                    ? x.Vehicle.RegistrationPlate
                    : null,

                VehicleBrand = x.Vehicle != null
                    ? x.Vehicle.Brand
                    : null,

                VehicleModel = x.Vehicle != null
                    ? x.Vehicle.Model
                    : null,

                CargoDescription = x.CargoDescription,

                LoadingAddress = x.LoadingAddress,
                UnloadingAddress = x.UnloadingAddress,

                PlannedStartAtUtc = DateTime.SpecifyKind(
                    x.PlannedStartAtUtc,
                    DateTimeKind.Utc),

                PlannedEndAtUtc = DateTime.SpecifyKind(
                    x.PlannedEndAtUtc,
                    DateTimeKind.Utc),

                RouteDistanceKm = x.RouteDistanceKm,

                AgreedPrice = x.AgreedPrice,

                Status = x.Status,

                CreatedAtUtc = DateTime.SpecifyKind(
                    x.CreatedAtUtc,
                    DateTimeKind.Utc)
            });

        return await PageResult<ListTransportOrdersQueryDto>
            .FromQueryableAsync(
                projectedQuery,
                request.Paging,
                ct);
    }
}