using Market.Application.Modules.Notifications.Common;

namespace Market.Application.Modules.Notifications.Queries.List;

public sealed class ListNotificationsQueryHandler(IAppDbContext ctx, IAppCurrentUser user)
    : IRequestHandler<ListNotificationsQuery, PageResult<NotificationDto>>
{
    public Task<PageResult<NotificationDto>> Handle(ListNotificationsQuery request, CancellationToken ct)
    {
        var query = NotificationAccess.ForCurrentUser(ctx, user).AsNoTracking()
            .OrderByDescending(n => n.CreatedAtUtc).ThenByDescending(n => n.Id)
            .Select(n => new NotificationDto(
                n.Id, n.Type, n.Title, n.Message,
                DateTime.SpecifyKind(n.CreatedAtUtc, DateTimeKind.Utc),
                n.ReadAtUtc.HasValue ? DateTime.SpecifyKind(n.ReadAtUtc.Value, DateTimeKind.Utc) : null,
                n.CmrDocument == null ? null : n.CmrDocument.TransportOrderId,
                n.CmrDocumentId, n.VehicleId, n.RegistrationExpiryDate));

        return PageResult<NotificationDto>.FromQueryableAsync(query, request.Paging, ct);
    }
}
