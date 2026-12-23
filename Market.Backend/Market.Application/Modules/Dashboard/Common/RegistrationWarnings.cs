using Market.Domain.Entities.Notifications;
using Market.Domain.Entities.Transport;

namespace Market.Application.Modules.Dashboard.Common;

internal static class RegistrationWarnings
{
    public static IQueryable<VehicleEntity> ForDate(IAppDbContext ctx, DateOnly today)
    {
        var lastDay = today.AddDays(NotificationEntity.Constraints.RegistrationWarningDays);
        return ctx.Vehicles.AsNoTracking().Where(v => !v.IsDeleted &&
            v.RegistrationExpiryDate >= today && v.RegistrationExpiryDate <= lastDay);
    }
}
