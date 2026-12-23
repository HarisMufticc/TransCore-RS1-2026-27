using Market.Application.Modules.Dashboard.Common;
using Market.Domain.Entities.Notifications;
using Market.Domain.Enums;

namespace Market.Application.Modules.Dashboard.Commands.RegistrationReminders;

public sealed class CreateRegistrationRemindersCommandHandler(
    IAppDbContext ctx, ITransactionService transactions, TimeProvider clock)
    : IRequestHandler<CreateRegistrationRemindersCommand, int>
{
    public async Task<int> Handle(CreateRegistrationRemindersCommand request, CancellationToken ct)
    {
        var created = 0;
        await transactions.ExecuteSerializableAsync(async token =>
        {
            var recipients = ctx.Users.AsNoTracking().Where(u => !u.IsDeleted && u.IsEnabled &&
                (u.Role == UserRole.Owner || u.Role == UserRole.Dispatcher));

            // A read or soft-deleted notification still counts as delivered for this expiry.
            var existing = ctx.Notifications.IgnoreQueryFilters()
                .Where(n => n.Type == NotificationType.VehicleRegistrationExpiring);
            var pending = await (
                from vehicle in RegistrationWarnings.ForDate(ctx, request.Today)
                from recipient in recipients
                where !existing.Any(n => n.RecipientUserId == recipient.Id && n.VehicleId == vehicle.Id
                    && n.RegistrationExpiryDate == vehicle.RegistrationExpiryDate)
                select new
                {
                    RecipientId = recipient.Id,
                    VehicleId = vehicle.Id,
                    vehicle.RegistrationPlate,
                    Expiry = vehicle.RegistrationExpiryDate
                }).ToListAsync(token);

            if (pending.Count == 0) return;

            var now = clock.GetUtcNow().UtcDateTime;
            foreach (var item in pending)
            {
                ctx.Notifications.Add(new NotificationEntity
                {
                    RecipientUserId = item.RecipientId,
                    Type = NotificationType.VehicleRegistrationExpiring,
                    VehicleId = item.VehicleId,
                    RegistrationExpiryDate = item.Expiry,
                    DeduplicationKey = FormattableString.Invariant($"registration:{item.VehicleId}:{item.Expiry:yyyyMMdd}"),
                    Title = "Istek registracije vozila",
                    Message = $"Registracija vozila {item.RegistrationPlate} ističe {item.Expiry:dd.MM.yyyy.}",
                    CreatedAtUtc = now
                });
            }

            await ctx.SaveChangesAsync(token);
            created = pending.Count;
        }, ct);
        return created;
    }
}
