using Market.Application.Modules.CmrDocuments.Common;
using Market.Domain.Enums;

namespace Market.Application.Modules.CmrDocuments.Commands.Accept;

public sealed class AcceptCmrDocumentCommandHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser,
    ITransactionService transactionService)
    : IRequestHandler<AcceptCmrDocumentCommand>
{
    public Task Handle(AcceptCmrDocumentCommand request, CancellationToken ct)
    {
        return transactionService.ExecuteSerializableAsync(async token =>
        {
            var document = await CmrDocumentAccessRules.GetDocumentForReviewAsync(
                ctx, currentUser, request.TransportOrderId, request.DocumentId, token);

            document.ReviewStatus = CmrReviewStatus.Accepted;
            document.ReviewedByUserId = currentUser.UserId;
            document.ReviewedAtUtc = DateTime.UtcNow;
            document.RejectionReason = null;

            await ctx.SaveChangesAsync(token);
        }, ct);
    }
}
