using Market.Application.Modules.DriverTransports.Common;
using Market.Application.Modules.TransportOrders.Common;
using Market.Domain.Entities.Transport;
using Market.Domain.Enums;

namespace Market.Application.Modules.DriverTransports.Commands.Start;

public sealed class StartDriverTransportCommandHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser,
    ITransactionService transactionService)
    : IRequestHandler<StartDriverTransportCommand>
{
    public Task Handle(StartDriverTransportCommand request, CancellationToken ct)
        => transactionService.ExecuteSerializableAsync(
            token => StartAsync(request, token), ct);

    private async Task StartAsync(StartDriverTransportCommand request, CancellationToken ct)
    {
        var driverId = await DriverTransportAccessRules.GetActiveDriverIdAsync(ctx, currentUser, ct);
        var order = await DriverTransportAccessRules.GetAccessibleOrders(ctx, driverId)
            .SingleOrDefaultAsync(x => x.Id == request.Id, ct)
            ?? throw new MarketNotFoundException("Transportni nalog nije pronađen.");

        const TransportOrderStatus nextStatus = TransportOrderStatus.InProgress;
        if (!TransportOrderStatusRules.CanTransition(order.Status, nextStatus))
        {
            throw new MarketConflictException(
                "Moguće je započeti samo dodijeljeni transport.");
        }

        if (!order.VehicleId.HasValue || !await ctx.Vehicles.AnyAsync(x =>
            x.Id == order.VehicleId && !x.IsDeleted && x.IsEnabled, ct))
        {
            throw new MarketConflictException("Transport nema aktivno dodijeljeno vozilo.");
        }

        if (order.PlannedEndAtUtc <= order.PlannedStartAtUtc ||
            order.ActualStartAtUtc.HasValue || order.ActualEndAtUtc.HasValue ||
            order.EndingMileageKm.HasValue)
        {
            throw new MarketConflictException("Podaci naloga nisu usklađeni s početkom transporta.");
        }

        var now = DateTime.UtcNow;
        order.ActualStartAtUtc = now;

        ctx.TransportStatusHistories.Add(new TransportStatusHistoryEntity
        {
            TransportOrderId = order.Id,
            PreviousStatus = order.Status,
            NewStatus = nextStatus,
            ChangedByUserId = currentUser.UserId!.Value,
            ChangedAtUtc = now
        });

        order.Status = nextStatus;
        await ctx.SaveChangesAsync(ct);
    }
}
