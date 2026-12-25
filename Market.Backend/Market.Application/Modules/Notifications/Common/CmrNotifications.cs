using Market.Domain.Entities.Documents;
using Market.Domain.Entities.Notifications;
using Market.Domain.Enums;

namespace Market.Application.Modules.Notifications.Common;

internal static class CmrNotifications
{
    // Stage notifications in the same unit of work as the document.
    public static async Task OnSubmittedAsync(IAppDbContext ctx, CmrDocumentEntity document, CancellationToken ct)
    {
        var recipients = await ctx.Users.AsNoTracking()
            .Where(u => !u.IsDeleted && u.IsEnabled && u.Role == UserRole.Dispatcher)
            .Select(u => u.Id)
            .ToListAsync(ct);

        foreach (var id in recipients)
        {
            ctx.Notifications.Add(new NotificationEntity
            {
                RecipientUserId = id,
                Type = NotificationType.CmrSubmitted,
                CmrDocument = document,
                DeduplicationKey = FormattableString.Invariant($"cmr:submitted:{document.TransportOrderId}:{document.VersionNumber}"),
                Title = "CMR čeka pregled",
                Message = $"Dostavljena je verzija {document.VersionNumber} CMR dokumenta za nalog #{document.TransportOrderId}.",
                CreatedAtUtc = document.UploadedAtUtc
            });
        }
    }

    public static void OnRejected(IAppDbContext ctx, CmrDocumentEntity document)
    {
        ctx.Notifications.Add(new NotificationEntity
        {
            RecipientUserId = document.UploadedByUserId,
            Type = NotificationType.CmrRejected,
            CmrDocumentId = document.Id,
            DeduplicationKey = FormattableString.Invariant($"cmr:rejected:{document.Id}"),
            Title = "CMR dokument je odbijen",
            Message = $"Nalog #{document.TransportOrderId}, verzija {document.VersionNumber}. Razlog odbijanja: {document.RejectionReason}",
            CreatedAtUtc = document.ReviewedAtUtc!.Value
        });
    }
}
