using Market.Application.Modules.Dashboard.Common;
using Market.Domain.Enums;

namespace Market.Application.Modules.Dashboard.Queries.Get;

public sealed class GetDashboardQueryHandler(IAppDbContext ctx, IAppCurrentUser user, TimeProvider clock)
    : IRequestHandler<GetDashboardQuery, GetDashboardResponse>
{
    public async Task<GetDashboardResponse> Handle(GetDashboardQuery request, CancellationToken ct)
    {
        if (!user.IsAuthenticated || user.UserId is null)
            throw new MarketUnauthorizedException("Korisnik nije autentifikovan.");
        if (!user.IsOwner && !user.IsDispatcher)
            throw new MarketForbiddenException("Nemate ovlaštenje za pristup kontrolnoj ploči.");

        var now = clock.GetUtcNow().UtcDateTime;
        var today = DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(now,
            TimeZoneInfo.FindSystemTimeZoneById("Europe/Sarajevo")));

        // Preserve historical resource names without counting deleted orders.
        var orders = ctx.TransportOrders.IgnoreQueryFilters().AsNoTracking().Where(o => !o.IsDeleted);
        var counts = await orders.GroupBy(o => o.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Status, x => x.Count, ct);
        var statuses = Enum.GetValues<TransportOrderStatus>()
            .Select(status => new OrderStatusCountDto(status, counts.GetValueOrDefault(status))).ToArray();

        var departures = await orders
            .Where(o => o.PlannedStartAtUtc >= now &&
                (o.Status == TransportOrderStatus.Planned || o.Status == TransportOrderStatus.Assigned))
            .OrderBy(o => o.PlannedStartAtUtc).ThenBy(o => o.Id)
            .Select(o => new UpcomingDepartureDto(
                o.Id, o.Status, DateTime.SpecifyKind(o.PlannedStartAtUtc, DateTimeKind.Utc),
                o.Client.Name, o.LoadingAddress, o.UnloadingAddress, o.DriverId,
                o.Driver == null ? null : o.Driver.FirstName + " " + o.Driver.LastName,
                o.VehicleId, o.Vehicle == null ? null : o.Vehicle.RegistrationPlate))
            .ToListAsync(ct);

        var registrations = await RegistrationWarnings.ForDate(ctx, today)
            .OrderBy(v => v.RegistrationExpiryDate).ThenBy(v => v.Id)
            .Select(v => new RegistrationWarningDto(
                v.Id, v.RegistrationPlate, v.Brand, v.Model, v.RegistrationExpiryDate))
            .ToListAsync(ct);

        var cmr = await orders.Where(o => o.Status == TransportOrderStatus.Completed)
            .Select(o => new
            {
                o.Id,
                ClientName = o.Client.Name,
                Latest = o.CmrDocuments.Where(d => !d.IsDeleted)
                    .OrderByDescending(d => d.VersionNumber)
                    .Select(d => (CmrReviewStatus?)d.ReviewStatus).FirstOrDefault()
            })
            .Where(o => o.Latest == null || o.Latest != CmrReviewStatus.Accepted)
            .OrderBy(o => o.Id)
            .Select(o => new CmrWarningDto(o.Id, o.ClientName, o.Latest))
            .ToListAsync(ct);

        return new GetDashboardResponse(counts.Values.Sum(), statuses, departures, registrations, cmr);
    }
}
