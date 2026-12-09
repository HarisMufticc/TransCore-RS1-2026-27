namespace Market.Application.Modules.TransportOrders.Queries.GetById;

public sealed class GetTransportOrderByIdQueryHandler(IAppDbContext ctx)
    : IRequestHandler<GetTransportOrderByIdQuery, GetTransportOrderByIdQueryDto>
{
    public async Task<GetTransportOrderByIdQueryDto> Handle(
        GetTransportOrderByIdQuery request, CancellationToken ct)
    {
        // Keep historical clients visible while explicitly excluding deleted orders.
        var order = await ctx.TransportOrders
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => x.Id == request.Id && !x.IsDeleted)
            .Select(x => new GetTransportOrderByIdQueryDto
            {
                Id = x.Id,
                ClientId = x.ClientId,
                ClientName = x.Client.Name,
                CargoDescription = x.CargoDescription,
                LoadingAddress = x.LoadingAddress,
                UnloadingAddress = x.UnloadingAddress,
                LoadingLatitude = x.LoadingLatitude,
                LoadingLongitude = x.LoadingLongitude,
                UnloadingLatitude = x.UnloadingLatitude,
                UnloadingLongitude = x.UnloadingLongitude,
                RouteDistanceKm = x.RouteDistanceKm,
                PlannedStartAtUtc = DateTime.SpecifyKind(x.PlannedStartAtUtc, DateTimeKind.Utc),
                PlannedEndAtUtc = DateTime.SpecifyKind(x.PlannedEndAtUtc, DateTimeKind.Utc),
                AgreedPrice = x.AgreedPrice,
                Status = x.Status,
                Notes = x.Notes,
                CreatedByUserId = x.CreatedByUserId,
                CreatedAtUtc = DateTime.SpecifyKind(x.CreatedAtUtc, DateTimeKind.Utc)
            })
            .FirstOrDefaultAsync(ct);

        return order ?? throw new MarketNotFoundException("Transportni nalog nije pronađen.");
    }
}
