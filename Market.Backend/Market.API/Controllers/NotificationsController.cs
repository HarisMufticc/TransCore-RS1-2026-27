using Market.Application.Modules.Notifications.Commands.MarkAsRead;
using Market.Application.Modules.Notifications.Queries.List;
using Market.Application.Modules.Notifications.Queries.UnreadCount;

namespace Market.API.Controllers;

[ApiController]
[Authorize]
[Route("api/notifications")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class NotificationsController(ISender sender) : ControllerBase
{
    [HttpGet]
    public Task<PageResult<NotificationDto>> List([FromQuery] ListNotificationsQuery query, CancellationToken ct)
        => sender.Send(query, ct);

    [HttpGet("unread-count")]
    public Task<UnreadCountDto> UnreadCount(CancellationToken ct)
        => sender.Send(new GetUnreadCountQuery(), ct);

    [HttpPost("{id:int}/read")]
    public async Task<IActionResult> Read(int id, CancellationToken ct)
    {
        await sender.Send(new MarkNotificationAsReadCommand(id), ct);
        return NoContent();
    }
}
