using Market.Domain.Entities.Transport;
using Market.Domain.Enums;

namespace Market.Application.Modules.TransportOrders.Commands.Create;

public sealed class CreateTransportOrderCommandHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser,
    IRoutingService routingService)
    : IRequestHandler<CreateTransportOrderCommand, int>
{
    public async Task<int> Handle(
        CreateTransportOrderCommand request,
        CancellationToken ct)
    {
        // Resolve the authenticated user
        var userId = currentUser.UserId
            ?? throw new MarketUnauthorizedException(
                "Korisnik nije autentifikovan.");

        // Validate the selected client
        var clientExists = await ctx.Clients.AnyAsync(x =>
            x.Id == request.ClientId &&
            !x.IsDeleted, ct);

        if (!clientExists)
            throw new MarketNotFoundException(
                "Odabrani klijent nije pronađen.");

        // Create the transport order
        var transportOrder = new TransportOrderEntity
        {
            ClientId = request.ClientId,
            CreatedByUserId = userId,

            CargoDescription = request.CargoDescription.Trim(),

            LoadingAddress = request.LoadingAddress.Trim(),
            UnloadingAddress = request.UnloadingAddress.Trim(),

            LoadingLatitude = NormalizeCoordinate(
                request.LoadingLatitude),

            LoadingLongitude = NormalizeCoordinate(
                request.LoadingLongitude),

            UnloadingLatitude = NormalizeCoordinate(
                request.UnloadingLatitude),

            UnloadingLongitude = NormalizeCoordinate(
                request.UnloadingLongitude),

            RouteDistanceKm = null,

            PlannedStartAtUtc = request.PlannedStartAtUtc,
            PlannedEndAtUtc = request.PlannedEndAtUtc,

            AgreedPrice = request.AgreedPrice!.Value,

            Notes = string.IsNullOrWhiteSpace(request.Notes)
                ? null
                : request.Notes.Trim(),

            Status = TransportOrderStatus.Draft,

            DriverId = null,
            VehicleId = null
        };

        if (routingService.IsEnabled && transportOrder.LoadingLatitude.HasValue &&
            transportOrder.LoadingLongitude.HasValue && transportOrder.UnloadingLatitude.HasValue &&
            transportOrder.UnloadingLongitude.HasValue)
        {
            try
            {
                var route = await routingService.CalculateRouteAsync(
                    new GeoCoordinate(transportOrder.LoadingLatitude.Value, transportOrder.LoadingLongitude.Value),
                    new GeoCoordinate(transportOrder.UnloadingLatitude.Value, transportOrder.UnloadingLongitude.Value), ct);
                transportOrder.RouteDistanceKm = route.DistanceKm;
            }
            catch (MarketBusinessRuleException ex) when (ex.Code is
                "routing.provider.disabled" or "routing.provider.unavailable" or "routing.provider.timeout" or
                "routing.provider.unauthorized" or "routing.provider.rateLimit" or "routing.response.invalid" or
                "routing.route.unavailable" or "routing.request.invalid")
            {
                // A routing failure must not prevent saving a valid draft.
                transportOrder.RouteDistanceKm = null;
            }
        }
        ct.ThrowIfCancellationRequested();

        ctx.TransportOrders.Add(transportOrder);
        ctx.TransportStatusHistories.Add(new TransportStatusHistoryEntity
        {
            TransportOrder = transportOrder,
            PreviousStatus = null,
            NewStatus = TransportOrderStatus.Draft,
            ChangedByUserId = userId,
            ChangedAtUtc = DateTime.UtcNow
        });

        await ctx.SaveChangesAsync(ct);

        return transportOrder.Id;
    }

    private static decimal? NormalizeCoordinate(decimal? value)
    {
        return value.HasValue
            ? Math.Round(
                value.Value,
                TransportOrderEntity.Constraints.CoordinateScale,
                MidpointRounding.AwayFromZero)
            : null;
    }
}