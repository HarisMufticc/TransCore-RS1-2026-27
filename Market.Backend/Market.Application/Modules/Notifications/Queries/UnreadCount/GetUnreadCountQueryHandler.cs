using Market.Application.Modules.Notifications.Common;

namespace Market.Application.Modules.Notifications.Queries.UnreadCount;

public sealed class GetUnreadCountQueryHandler(IAppDbContext ctx, IAppCurrentUser user)
    : IRequestHandler<GetUnreadCountQuery, UnreadCountDto>
{
    public async Task<UnreadCountDto> Handle(GetUnreadCountQuery request, CancellationToken ct)
    {
        var count = await NotificationAccess.ForCurrentUser(ctx, user)
            .CountAsync(n => n.ReadAtUtc == null, ct);
        return new UnreadCountDto(count);
    }
}
