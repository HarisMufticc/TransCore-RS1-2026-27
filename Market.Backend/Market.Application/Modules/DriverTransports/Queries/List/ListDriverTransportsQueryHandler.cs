using Market.Application.Modules.DriverTransports.Common;

namespace Market.Application.Modules.DriverTransports.Queries.List;

public sealed class ListDriverTransportsQueryHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser)
    : IRequestHandler<
        ListDriverTransportsQuery,
        PageResult<ListDriverTransportsQueryDto>>
{
    public async Task<PageResult<ListDriverTransportsQueryDto>> Handle(
        ListDriverTransportsQuery request,
        CancellationToken ct)
    {
        // Resolve the authenticated driver's profile.
        var driverId = await DriverTransportAccessRules
            .GetActiveDriverIdAsync(ctx, currentUser, ct);

        // Restrict the query to accessible transport orders.
        var query = DriverTransportAccessRules
            .GetAccessibleOrders(ctx, driverId)
            .IgnoreQueryFilters()
            .AsNoTracking();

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

        // Status filter
        if (request.Status.HasValue)
        {
            query = query.Where(x =>
                x.Status == request.Status.Value);
        }

        // Sorting and projection
        var projectedQuery = query
            .OrderByDescending(x => x.PlannedStartAtUtc)
            .ThenByDescending(x => x.Id)
            .Select(x => new ListDriverTransportsQueryDto
            {
                Id = x.Id,

                ClientName = x.Client.Name,

                CargoDescription = x.CargoDescription,

                LoadingAddress = x.LoadingAddress,
                UnloadingAddress = x.UnloadingAddress,

                VehicleRegistrationPlate = x.Vehicle != null
                    ? x.Vehicle.RegistrationPlate
                    : null,

                VehicleBrand = x.Vehicle != null
                    ? x.Vehicle.Brand
                    : null,

                VehicleModel = x.Vehicle != null
                    ? x.Vehicle.Model
                    : null,

                PlannedStartAtUtc = DateTime.SpecifyKind(
                    x.PlannedStartAtUtc,
                    DateTimeKind.Utc),

                PlannedEndAtUtc = DateTime.SpecifyKind(
                    x.PlannedEndAtUtc,
                    DateTimeKind.Utc),

                ActualStartAtUtc = x.ActualStartAtUtc,

                ActualEndAtUtc = x.ActualEndAtUtc,

                EndingMileageKm = x.EndingMileageKm,

                RouteDistanceKm = x.RouteDistanceKm,

                Status = x.Status
            });

        // Return the requested page.
        return await PageResult<ListDriverTransportsQueryDto>
            .FromQueryableAsync(
                projectedQuery,
                request.Paging,
                ct);
    }
}