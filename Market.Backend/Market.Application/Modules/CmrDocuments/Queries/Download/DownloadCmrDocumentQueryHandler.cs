using System.IO;
using Market.Application.Modules.CmrDocuments.Common;
using Microsoft.Extensions.Logging;

namespace Market.Application.Modules.CmrDocuments.Queries.Download;

/// <summary>
/// Retrieves a privately stored CMR document
/// after verifying the current user's access rights.
/// </summary>
public sealed class DownloadCmrDocumentQueryHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser,
    ICmrFileStorage fileStorage,
    ILogger<DownloadCmrDocumentQueryHandler> logger)
    : IRequestHandler<
        DownloadCmrDocumentQuery,
        DownloadCmrDocumentResponse>
{
    public async Task<DownloadCmrDocumentResponse> Handle(
        DownloadCmrDocumentQuery request,
        CancellationToken ct)
    {
        // Resolve transport orders accessible to the current user.
        var accessibleOrders = await CmrDocumentAccessRules
            .GetAccessibleOrdersAsync(
                ctx,
                currentUser,
                ct);

        // Retrieve metadata only for an authorized document.
        var document = await ctx.CmrDocuments
            .AsNoTracking()
            .Where(x =>
                !x.IsDeleted &&
                x.Id == request.DocumentId &&
                x.TransportOrderId == request.TransportOrderId &&
                accessibleOrders.Any(
                    order => order.Id == x.TransportOrderId))
            .Select(x => new
            {
                x.Id,
                x.OriginalFileName,
                x.StorageKey,
                x.ContentType,
                x.FileSizeBytes
            })
            .SingleOrDefaultAsync(ct)
            ?? throw new MarketNotFoundException(
                "CMR dokument nije pronađen.");

        Stream content;

        try
        {
            // Open the private file only after authorization succeeds.
            content = await fileStorage.OpenReadAsync(
                document.StorageKey,
                ct);
        }
        catch (FileNotFoundException ex)
        {
            logger.LogError(
                ex,
                "Physical file for CMR document {DocumentId} was not found.",
                document.Id);

            throw new MarketNotFoundException(
                "Datoteka CMR dokumenta nije dostupna.");
        }
        catch (DirectoryNotFoundException ex)
        {
            logger.LogError(
                ex,
                "Storage directory for CMR document {DocumentId} was not found.",
                document.Id);

            throw new MarketNotFoundException(
                "Datoteka CMR dokumenta nije dostupna.");
        }

        // A length check detects truncation or extra bytes, not same-size corruption.
        long? actualLength = null;
        try
        {
            if (content.CanSeek)
                actualLength = content.Length;
        }
        catch (Exception ex) when (ex is IOException or NotSupportedException or ObjectDisposedException)
        {
            logger.LogError(ex, "Cannot read length for CMR document {DocumentId}.", document.Id);
        }

        if (actualLength != document.FileSizeBytes)
        {
            await content.DisposeAsync();
            logger.LogError(
                "CMR document {DocumentId} has invalid length. Expected {ExpectedLength}, actual {ActualLength}.",
                document.Id, document.FileSizeBytes, actualLength);

            throw new MarketNotFoundException(
                "CMR dokument je oštećen ili trenutno nije dostupan.");
        }

        // Transfer stream ownership to the API layer.
        return new DownloadCmrDocumentResponse
        {
            FileName = document.OriginalFileName,
            ContentType = document.ContentType,
            FileSizeBytes = document.FileSizeBytes,
            Content = content
        };
    }
}
