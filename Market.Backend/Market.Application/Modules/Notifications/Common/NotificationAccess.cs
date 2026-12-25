using Market.Domain.Entities.Notifications;
using Market.Domain.Enums;

namespace Market.Application.Modules.Notifications.Common;

internal static class NotificationAccess
{
    public static IQueryable<NotificationEntity> ForCurrentUser(IAppDbContext ctx, IAppCurrentUser user)
    {
        if (!user.IsAuthenticated || user.UserId is not int id)
            throw new MarketUnauthorizedException("Korisnik nije autentifikovan.");

        var own = ctx.Notifications.Where(n => !n.IsDeleted && n.RecipientUserId == id);

        // A role change must not expose messages intended for a previous role.
        if (user.IsDriver)
            return own.Where(n => n.Type == NotificationType.CmrRejected);
        if (user.IsDispatcher)
            return own.Where(n => n.Type == NotificationType.CmrSubmitted ||
                n.Type == NotificationType.VehicleRegistrationExpiring);
        if (user.IsOwner)
            return own.Where(n => n.Type == NotificationType.VehicleRegistrationExpiring);

        throw new MarketForbiddenException("Nemate pristup obavijestima.");
    }
}
