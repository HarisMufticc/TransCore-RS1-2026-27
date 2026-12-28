namespace Market.Application.Modules.TransportOrders.Queries.GetById;

using Market.Domain.Enums;

public sealed class GetTransportOrderByIdQueryHandler(IAppDbContext ctx)
    : IRequestHandler<GetTransportOrderByIdQuery, GetTransportOrderByIdQueryDto>
{
    public async Task<GetTransportOrderByIdQueryDto> Handle(
        GetTransportOrderByIdQuery request,
        CancellationToken ct)
    {
        // Keep historical resources visible while
        // explicitly excluding deleted orders.
        var order = await ctx.TransportOrders
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => x.Id == request.Id && !x.IsDeleted)
            .Select(x => new GetTransportOrderByIdQueryDto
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

                LoadingLatitude = x.LoadingLatitude,
                LoadingLongitude = x.LoadingLongitude,

                UnloadingLatitude = x.UnloadingLatitude,
                UnloadingLongitude = x.UnloadingLongitude,

                RouteDistanceKm = x.RouteDistanceKm,

                PlannedStartAtUtc = DateTime.SpecifyKind(
                    x.PlannedStartAtUtc,
                    DateTimeKind.Utc),

                PlannedEndAtUtc = DateTime.SpecifyKind(
                    x.PlannedEndAtUtc,
                    DateTimeKind.Utc),

                AgreedPrice = x.AgreedPrice,

                Status = x.Status,

                LatestCmrReviewStatus = x.CmrDocuments
                    .Where(d => !d.IsDeleted)
                    .OrderByDescending(d => d.VersionNumber)
                    .Select(d => (CmrReviewStatus?)d.ReviewStatus)
                    .FirstOrDefault(),

                CancelledByUserId = x.StatusHistories
                    .Where(h => !h.IsDeleted && h.NewStatus == TransportOrderStatus.Cancelled)
                    .OrderByDescending(h => h.Id)
                    .Select(h => (int?)h.ChangedByUserId)
                    .FirstOrDefault(),

                CancelledAtUtc = x.StatusHistories
                    .Where(h => !h.IsDeleted && h.NewStatus == TransportOrderStatus.Cancelled)
                    .OrderByDescending(h => h.Id)
                    .Select(h => (DateTime?)DateTime.SpecifyKind(h.ChangedAtUtc, DateTimeKind.Utc))
                    .FirstOrDefault(),

                ClosedByUserId = x.StatusHistories
                    .Where(h => !h.IsDeleted && h.NewStatus == TransportOrderStatus.Closed)
                    .OrderByDescending(h => h.Id)
                    .Select(h => (int?)h.ChangedByUserId)
                    .FirstOrDefault(),

                ClosedAtUtc = x.StatusHistories
                    .Where(h => !h.IsDeleted && h.NewStatus == TransportOrderStatus.Closed)
                    .OrderByDescending(h => h.Id)
                    .Select(h => (DateTime?)DateTime.SpecifyKind(h.ChangedAtUtc, DateTimeKind.Utc))
                    .FirstOrDefault(),

                Notes = x.Notes,

                CreatedByUserId = x.CreatedByUserId,

                CreatedAtUtc = DateTime.SpecifyKind(
                    x.CreatedAtUtc,
                    DateTimeKind.Utc)
            })
            .FirstOrDefaultAsync(ct);

        return order ?? throw new MarketNotFoundException(
            "Transportni nalog nije pronađen.");
    }
}
