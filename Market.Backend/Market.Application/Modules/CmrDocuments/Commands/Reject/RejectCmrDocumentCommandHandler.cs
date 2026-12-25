using Market.Application.Modules.CmrDocuments.Common;
using Market.Application.Modules.Notifications.Common;
using Market.Domain.Enums;

namespace Market.Application.Modules.CmrDocuments.Commands.Reject;

public sealed class RejectCmrDocumentCommandHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser,
    ITransactionService transactionService)
    : IRequestHandler<RejectCmrDocumentCommand>
{
    public Task Handle(RejectCmrDocumentCommand request, CancellationToken ct)
    {
        return transactionService.ExecuteSerializableAsync(async token =>
        {
            var document = await CmrDocumentAccessRules.GetDocumentForReviewAsync(
                ctx, currentUser, request.TransportOrderId, request.DocumentId, token);

            document.ReviewStatus = CmrReviewStatus.Rejected;
            document.ReviewedByUserId = currentUser.UserId;
            document.ReviewedAtUtc = DateTime.UtcNow;
            document.RejectionReason = request.RejectionReason!.Trim();
            CmrNotifications.OnRejected(ctx, document);

            await ctx.SaveChangesAsync(token);
        }, ct);
    }
}
