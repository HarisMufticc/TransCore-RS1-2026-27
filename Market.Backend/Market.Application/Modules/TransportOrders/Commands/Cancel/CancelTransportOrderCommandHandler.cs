using Market.Application.Modules.TransportOrders.Common;
using Market.Domain.Entities.Transport;
using Market.Domain.Enums;

namespace Market.Application.Modules.TransportOrders.Commands.Cancel;

public sealed class CancelTransportOrderCommandHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser,
    ITransactionService transactionService)
    : IRequestHandler<CancelTransportOrderCommand>
{
    public Task Handle(CancelTransportOrderCommand request, CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new MarketUnauthorizedException("Korisnik nije autentifikovan.");

        if (!currentUser.IsOwner && !currentUser.IsDispatcher)
            throw new MarketForbiddenException("Nemate ovlaštenje za otkazivanje transportnog naloga.");

        return transactionService.ExecuteSerializableAsync(async token =>
        {
            var order = await ctx.TransportOrders
                .SingleOrDefaultAsync(x => x.Id == request.Id && !x.IsDeleted, token)
                ?? throw new MarketNotFoundException("Transportni nalog nije pronađen.");

            if (!TransportOrderStatusRules.CanTransition(order.Status, TransportOrderStatus.Cancelled))
                throw new MarketConflictException(
                    "Otkazati se može samo nalog u statusu Nacrt, Planiran ili Dodijeljen.");

            ctx.TransportStatusHistories.Add(new TransportStatusHistoryEntity
            {
                TransportOrderId = order.Id,
                PreviousStatus = order.Status,
                NewStatus = TransportOrderStatus.Cancelled,
                ChangedByUserId = userId,
                ChangedAtUtc = DateTime.UtcNow
            });
            order.Status = TransportOrderStatus.Cancelled;
            await ctx.SaveChangesAsync(token);
        }, ct);
    }
}
