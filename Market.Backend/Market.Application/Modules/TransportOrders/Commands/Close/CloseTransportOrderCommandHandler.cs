using Market.Application.Modules.TransportOrders.Common;
using Market.Domain.Entities.Transport;
using Market.Domain.Enums;

namespace Market.Application.Modules.TransportOrders.Commands.Close;

public sealed class CloseTransportOrderCommandHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser,
    ITransactionService transactionService)
    : IRequestHandler<CloseTransportOrderCommand>
{
    public Task Handle(CloseTransportOrderCommand request, CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new MarketUnauthorizedException("Korisnik nije autentifikovan.");

        if (!currentUser.IsOwner && !currentUser.IsDispatcher)
            throw new MarketForbiddenException("Nemate ovlaštenje za zatvaranje transportnog naloga.");

        return transactionService.ExecuteSerializableAsync(async token =>
        {
            var order = await ctx.TransportOrders
                .SingleOrDefaultAsync(x => x.Id == request.Id && !x.IsDeleted, token)
                ?? throw new MarketNotFoundException("Transportni nalog nije pronađen.");

            // Select the latest visible version before evaluating its decision.
            var latestCmr = await ctx.CmrDocuments
                .Where(x => x.TransportOrderId == order.Id && !x.IsDeleted)
                .OrderByDescending(x => x.VersionNumber)
                .Select(x => (CmrReviewStatus?)x.ReviewStatus)
                .FirstOrDefaultAsync(token);

            var reason = TransportOrderClosureRules.GetBlockReason(order.Status, latestCmr);
            if (reason != null)
                throw new MarketConflictException(reason);

            ctx.TransportStatusHistories.Add(new TransportStatusHistoryEntity
            {
                TransportOrderId = order.Id,
                PreviousStatus = order.Status,
                NewStatus = TransportOrderStatus.Closed,
                ChangedByUserId = userId,
                ChangedAtUtc = DateTime.UtcNow
            });
            order.Status = TransportOrderStatus.Closed;
            await ctx.SaveChangesAsync(token);
        }, ct);
    }
}
