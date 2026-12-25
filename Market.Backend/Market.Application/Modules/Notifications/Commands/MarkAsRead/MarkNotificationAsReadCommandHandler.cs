using Market.Application.Modules.Notifications.Common;

namespace Market.Application.Modules.Notifications.Commands.MarkAsRead;

public sealed class MarkNotificationAsReadCommandHandler(
    IAppDbContext ctx, IAppCurrentUser user, TimeProvider clock, ITransactionService transactions)
    : IRequestHandler<MarkNotificationAsReadCommand>
{
    public Task Handle(MarkNotificationAsReadCommand request, CancellationToken ct)
        => transactions.ExecuteSerializableAsync(async token =>
        {
            var notification = await NotificationAccess.ForCurrentUser(ctx, user)
                .SingleOrDefaultAsync(n => n.Id == request.Id, token)
                ?? throw new MarketNotFoundException("Obavijest nije pronađena.");

            if (notification.ReadAtUtc.HasValue) return;

            notification.ReadAtUtc = clock.GetUtcNow().UtcDateTime;
            await ctx.SaveChangesAsync(token);
        }, ct);
}
