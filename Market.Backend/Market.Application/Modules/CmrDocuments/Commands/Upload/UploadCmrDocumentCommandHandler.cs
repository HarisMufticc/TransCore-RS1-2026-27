using Market.Application.Modules.CmrDocuments.Common;
using Market.Application.Modules.Notifications.Common;
using Market.Domain.Entities.Documents;
using Market.Domain.Enums;
using FluentValidation.Results;
using Microsoft.Extensions.Logging;

namespace Market.Application.Modules.CmrDocuments.Commands.Upload;

/// <summary>
/// Handles CMR document submissions, versioning,
/// private file storage and database persistence.
/// </summary>
public sealed class UploadCmrDocumentCommandHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser,
    ICmrFileStorage fileStorage,
    ITransactionService transactionService,
    ILogger<UploadCmrDocumentCommandHandler> logger)
    : IRequestHandler<UploadCmrDocumentCommand, int>
{
    public async Task<int> Handle(
        UploadCmrDocumentCommand request,
        CancellationToken ct)
    {
        var extension = CmrFileValidationRules
            .GetValidatedExtension(request.OriginalFileName);

        // Validate the actual file signature before storage.
        try
        {
            await CmrFileValidationRules
                .ValidateFileSignatureAsync(
                    request.Content,
                    extension,
                    ct);
        }
        catch (ArgumentException ex)
        {
            throw new ValidationException(
                new[]
                {
                    new ValidationFailure(
                        nameof(request.Content),
                        ex.Message)
                });
        }

        // Ensure that the entire document is stored.
        request.Content.Position = 0;

        string? storageKey = null;
        var documentId = 0;
        var databaseWriteCompleted = false;

        try
        {
            // Protect version checks and database writes
            // from concurrent submissions.
            await transactionService.ExecuteSerializableAsync(
                async token =>
                {
                    var order = await CmrDocumentAccessRules
                        .GetOrderForUploadAsync(
                            ctx,
                            currentUser,
                            request.TransportOrderId,
                            token);

                    // Resolve the latest historical document version.
                    var latestDocument = await ctx.CmrDocuments
                        .IgnoreQueryFilters()
                        .AsNoTracking()
                        .Where(x =>
                            x.TransportOrderId == order.Id)
                        .OrderByDescending(x => x.VersionNumber)
                        .FirstOrDefaultAsync(token);

                    CmrDocumentAccessRules.EnsureCanSubmitVersion(
                        latestDocument?.ReviewStatus);

                    var nextVersion = latestDocument is null
                        ? CmrDocumentEntity.Constraints
                            .MinimumVersionNumber
                        : latestDocument.VersionNumber + 1;

                    // Store the file using a generated storage key.
                    storageKey = await fileStorage.SaveAsync(
                        request.Content,
                        extension,
                        token);

                    // Create a new version without modifying
                    // previously submitted documents.
                    var document = new CmrDocumentEntity
                    {
                        TransportOrderId = order.Id,
                        VersionNumber = nextVersion,

                        OriginalFileName = request.OriginalFileName,
                        StorageKey = storageKey,

                        ContentType = CmrFileValidationRules
                            .GetExpectedContentType(extension),

                        FileSizeBytes = request.FileSizeBytes,

                        UploadedByUserId = currentUser.UserId!.Value,
                        UploadedAtUtc = DateTime.UtcNow,

                        ReviewStatus = CmrReviewStatus.PendingReview
                    };

                    ctx.CmrDocuments.Add(document);
                    await CmrNotifications.OnSubmittedAsync(ctx, document, token);

                    await ctx.SaveChangesAsync(token);

                    databaseWriteCompleted = true;
                    documentId = document.Id;

                }, ct);

            return documentId;
        }
        catch
        {
            if (storageKey is not null)
            {
                if (!databaseWriteCompleted)
                {
                    // Remove the new file when database
                    // persistence fails before the commit stage.
                    try
                    {
                        await fileStorage.DeleteAsync(
                            storageKey,
                            CancellationToken.None);
                    }
                    catch (Exception cleanupException)
                    {
                        logger.LogError(
                            cleanupException,
                            "Failed to clean up CMR file {StorageKey}.",
                            storageKey);
                    }
                }
                else
                {
                    // A commit failure may have an uncertain outcome.
                    // Retain the file to avoid breaking a committed record.
                    logger.LogWarning(
                        "CMR transaction outcome requires verification. " +
                        "File retained: {StorageKey}.",
                        storageKey);
                }
            }

            throw;
        }
    }
}
