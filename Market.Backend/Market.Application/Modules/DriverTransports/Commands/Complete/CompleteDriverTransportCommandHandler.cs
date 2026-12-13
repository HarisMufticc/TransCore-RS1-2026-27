using Market.Application.Modules.DriverTransports.Common;
using Market.Application.Modules.TransportOrders.Common;
using Market.Domain.Entities.Transport;
using Market.Domain.Enums;

namespace Market.Application.Modules.DriverTransports.Commands.Complete;

public sealed class CompleteDriverTransportCommandHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser,
    ITransactionService transactionService)
    : IRequestHandler<CompleteDriverTransportCommand>
{
    public Task Handle(CompleteDriverTransportCommand request, CancellationToken ct)
        => transactionService.ExecuteSerializableAsync(
            token => CompleteAsync(request, token), ct);

    private async Task CompleteAsync(CompleteDriverTransportCommand request, CancellationToken ct)
    {
        var driverId = await DriverTransportAccessRules.GetActiveDriverIdAsync(ctx, currentUser, ct);
        var order = await DriverTransportAccessRules.GetAccessibleOrders(ctx, driverId)
            .SingleOrDefaultAsync(x => x.Id == request.Id, ct)
            ?? throw new MarketNotFoundException("Transportni nalog nije pronađen.");

        const TransportOrderStatus nextStatus = TransportOrderStatus.Completed;
        if (!TransportOrderStatusRules.CanTransition(order.Status, nextStatus))
        {
            throw new MarketConflictException(
                "Moguće je završiti samo transport koji je u toku.");
        }

        var now = DateTime.UtcNow;
        if (!order.ActualStartAtUtc.HasValue || order.ActualStartAtUtc.Value > now ||
            order.ActualEndAtUtc.HasValue || order.EndingMileageKm.HasValue)
        {
            throw new MarketConflictException("Podaci naloga nisu usklađeni sa završetkom transporta.");
        }

        order.ActualEndAtUtc = now;
        order.EndingMileageKm = request.EndingMileageKm;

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
