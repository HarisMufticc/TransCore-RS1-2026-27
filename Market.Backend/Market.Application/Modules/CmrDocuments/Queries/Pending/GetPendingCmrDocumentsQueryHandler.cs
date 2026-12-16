using Market.Application.Modules.CmrDocuments.Common;
using Market.Domain.Enums;

namespace Market.Application.Modules.CmrDocuments.Queries.Pending;

public sealed class GetPendingCmrDocumentsQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<GetPendingCmrDocumentsQuery, List<PendingCmrDocumentDto>>
{
    public Task<List<PendingCmrDocumentDto>> Handle(GetPendingCmrDocumentsQuery request, CancellationToken ct)
    {
        CmrDocumentAccessRules.EnsureDispatcher(currentUser);

        // Keep historical uploader names even when an account has been deleted.
        var documents = ctx.CmrDocuments.IgnoreQueryFilters().Where(x => !x.IsDeleted);
        return documents
            .Where(x => !x.TransportOrder.IsDeleted && x.TransportOrder.Status == TransportOrderStatus.Completed &&
                x.ReviewStatus == CmrReviewStatus.PendingReview &&
                !documents.Any(other => other.TransportOrderId == x.TransportOrderId &&
                    other.VersionNumber > x.VersionNumber))
            .OrderBy(x => x.UploadedAtUtc).ThenBy(x => x.Id)
            .Select(x => new PendingCmrDocumentDto(
                x.Id, x.TransportOrderId, x.VersionNumber, x.OriginalFileName,
                DateTime.SpecifyKind(x.UploadedAtUtc, DateTimeKind.Utc),
                x.UploadedByUser.Firstname + " " + x.UploadedByUser.Lastname))
            .ToListAsync(ct);
    }
}
