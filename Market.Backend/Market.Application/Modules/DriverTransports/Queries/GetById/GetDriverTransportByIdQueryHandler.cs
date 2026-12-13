using Market.Application.Modules.DriverTransports.Common;

namespace Market.Application.Modules.DriverTransports.Queries.GetById;

public sealed class GetDriverTransportByIdQueryHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser)
    : IRequestHandler<GetDriverTransportByIdQuery, GetDriverTransportByIdResponse>
{
    public async Task<GetDriverTransportByIdResponse> Handle(
        GetDriverTransportByIdQuery request,
        CancellationToken ct)
    {
        var driverId = await DriverTransportAccessRules.GetActiveDriverIdAsync(ctx, currentUser, ct);

        // Keep historical client and vehicle data while retaining the explicit access restrictions.
        return await DriverTransportAccessRules.GetAccessibleOrders(ctx, driverId)
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => x.Id == request.Id)
            .Select(x => new GetDriverTransportByIdResponse
            {
                Id = x.Id,
                ClientName = x.Client.Name,
                CargoDescription = x.CargoDescription,
                LoadingAddress = x.LoadingAddress,
                UnloadingAddress = x.UnloadingAddress,
                LoadingLatitude = x.LoadingLatitude,
                LoadingLongitude = x.LoadingLongitude,
                UnloadingLatitude = x.UnloadingLatitude,
                UnloadingLongitude = x.UnloadingLongitude,
                VehicleRegistrationPlate = x.Vehicle != null ? x.Vehicle.RegistrationPlate : null,
                VehicleBrand = x.Vehicle != null ? x.Vehicle.Brand : null,
                VehicleModel = x.Vehicle != null ? x.Vehicle.Model : null,
                Status = x.Status,
                PlannedStartAtUtc = DateTime.SpecifyKind(x.PlannedStartAtUtc, DateTimeKind.Utc),
                PlannedEndAtUtc = DateTime.SpecifyKind(x.PlannedEndAtUtc, DateTimeKind.Utc),
                ActualStartAtUtc = x.ActualStartAtUtc.HasValue
                    ? DateTime.SpecifyKind(x.ActualStartAtUtc.Value, DateTimeKind.Utc) : null,
                ActualEndAtUtc = x.ActualEndAtUtc.HasValue
                    ? DateTime.SpecifyKind(x.ActualEndAtUtc.Value, DateTimeKind.Utc) : null,
                RouteDistanceKm = x.RouteDistanceKm,
                EndingMileageKm = x.EndingMileageKm
            })
            .SingleOrDefaultAsync(ct)
            ?? throw new MarketNotFoundException("Transportni nalog nije pronađen.");
    }
}
