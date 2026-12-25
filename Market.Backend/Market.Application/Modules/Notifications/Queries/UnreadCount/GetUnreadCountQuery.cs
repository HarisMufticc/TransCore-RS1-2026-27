namespace Market.Application.Modules.Notifications.Queries.UnreadCount;

public sealed record GetUnreadCountQuery : IRequest<UnreadCountDto>;

public sealed record UnreadCountDto(int UnreadCount);
