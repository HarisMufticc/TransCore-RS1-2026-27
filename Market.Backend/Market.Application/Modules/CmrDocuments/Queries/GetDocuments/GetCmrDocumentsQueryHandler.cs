using Market.Application.Modules.CmrDocuments.Common;

namespace Market.Application.Modules.CmrDocuments.Queries.GetDocuments;

/// <summary>
/// Retrieves the CMR document history for an authorized transport order.
/// </summary>
public sealed class GetCmrDocumentsQueryHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser)
    : IRequestHandler<
        GetCmrDocumentsQuery,
        List<GetCmrDocumentsResponse>>
{
    public async Task<List<GetCmrDocumentsResponse>> Handle(
        GetCmrDocumentsQuery request,
        CancellationToken ct)
    {
        // Resolve transport orders accessible to the current user.
        var accessibleOrders = await CmrDocumentAccessRules
            .GetAccessibleOrdersAsync(ctx, currentUser, ct);

        // Verify that the requested transport order is accessible.
        var orderExists = await accessibleOrders
            .AsNoTracking()
            .AnyAsync(
                x => x.Id == request.TransportOrderId,
                ct);

        if (!orderExists)
        {
            throw new MarketNotFoundException(
                "Transportni nalog nije pronađen.");
        }

        // Restrict documents to the authorized transport order.
        // Preserve historical user data while excluding deleted documents.
        var documents = ctx.CmrDocuments
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x =>
                !x.IsDeleted &&
                x.TransportOrderId == request.TransportOrderId &&
                accessibleOrders.Any(o => o.Id == x.TransportOrderId));

        // Return document metadata ordered by version.
        return await documents
            .OrderByDescending(x => x.VersionNumber)
            .Select(x => new GetCmrDocumentsResponse
            {
                Id = x.Id,

                TransportOrderId = x.TransportOrderId,

                VersionNumber = x.VersionNumber,

                OriginalFileName = x.OriginalFileName,

                ContentType = x.ContentType,

                FileSizeBytes = x.FileSizeBytes,

                UploadedByUserId = x.UploadedByUserId,

                UploadedByName =
                    x.UploadedByUser.Firstname + " " +
                    x.UploadedByUser.Lastname,

                UploadedAtUtc = DateTime.SpecifyKind(
                    x.UploadedAtUtc,
                    DateTimeKind.Utc),

                ReviewStatus = x.ReviewStatus,

                ReviewedByUserId = x.ReviewedByUserId,

                ReviewedByName = x.ReviewedByUser != null
                    ? x.ReviewedByUser.Firstname + " " +
                      x.ReviewedByUser.Lastname
                    : null,

                ReviewedAtUtc = x.ReviewedAtUtc.HasValue
                    ? DateTime.SpecifyKind(
                        x.ReviewedAtUtc.Value,
                        DateTimeKind.Utc)
                    : null,

                RejectionReason = x.RejectionReason,

                // Identify the latest visible document version.
                IsLatestVersion = !documents.Any(other =>
                    other.VersionNumber > x.VersionNumber)
            })
            .ToListAsync(ct);
    }
}