using Market.Application.Modules.CmrDocuments.Commands.Upload;
using Market.Application.Modules.CmrDocuments.Commands.Accept;
using Market.Application.Modules.CmrDocuments.Commands.Reject;
using Market.Application.Modules.CmrDocuments.Queries.Pending;
using Market.Application.Modules.CmrDocuments.Queries.GetDocuments;
using Market.Application.Modules.CmrDocuments.Queries.Download;
using Market.Domain.Entities.Documents;
using Market.Shared.Constants;

namespace Market.API.Controllers;

/// <summary>
/// Provides authorized access to CMR document submission,
/// version history, downloading and image previews.
/// </summary>
[ApiController]
[Route("api/transport-orders/{transportOrderId:int}/cmr-documents")]
[Authorize]
[ResponseCache(
    NoStore = true,
    Location = ResponseCacheLocation.None)]
public sealed class CmrDocumentsController(ISender sender)
    : ControllerBase
{
    [HttpGet("~/api/cmr-documents/pending")]
    [Authorize(Policy = PolicyNames.Dispatcher)]
    public Task<List<PendingCmrDocumentDto>> Pending(CancellationToken ct)
        => sender.Send(new GetPendingCmrDocumentsQuery(), ct);

    [HttpPost("{documentId:int}/accept")]
    [Authorize(Policy = PolicyNames.Dispatcher)]
    public async Task<IActionResult> Accept(int transportOrderId, int documentId, CancellationToken ct)
    {
        await sender.Send(new AcceptCmrDocumentCommand
        {
            TransportOrderId = transportOrderId,
            DocumentId = documentId
        }, ct);
        return NoContent();
    }

    [HttpPost("{documentId:int}/reject")]
    [Authorize(Policy = PolicyNames.Dispatcher)]
    public async Task<IActionResult> Reject(int transportOrderId, int documentId,
        [FromBody] RejectCmrDocumentCommand command, CancellationToken ct)
    {
        command.TransportOrderId = transportOrderId;
        command.DocumentId = documentId;
        await sender.Send(command, ct);
        return NoContent();
    }

    // Allow additional space for multipart form headers and boundaries.
    private const long MaxRequestSizeBytes =
        CmrDocumentEntity.Constraints.MaxFileSizeBytes
        + 1024 * 1024;

    /// <summary>
    /// Submits a new CMR document version for a completed transport.
    /// Only the assigned driver may submit documentation.
    /// </summary>
    [HttpPost]
    [Authorize(Policy = PolicyNames.Driver)]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(MaxRequestSizeBytes)]
    [RequestFormLimits(
        MultipartBodyLengthLimit = MaxRequestSizeBytes)]
    public async Task<IActionResult> Upload(
        int transportOrderId,
        IFormFile file,
        CancellationToken ct)
    {
        // Keep the uploaded stream open until command execution completes.
        await using var content = file.OpenReadStream();

        var command = new UploadCmrDocumentCommand
        {
            TransportOrderId = transportOrderId,

            OriginalFileName = file.FileName,

            ContentType = file.ContentType,

            FileSizeBytes = file.Length,

            Content = content
        };

        var documentId = await sender.Send(command, ct);

        return CreatedAtAction(
            nameof(Download),
            new
            {
                transportOrderId,
                documentId
            },
            new { id = documentId });
    }

    /// <summary>
    /// Retrieves the document version history
    /// for an accessible transport order.
    /// </summary>
    [HttpGet]
    public Task<List<GetCmrDocumentsResponse>> GetDocuments(
        int transportOrderId,
        CancellationToken ct)
    {
        return sender.Send(
            new GetCmrDocumentsQuery
            {
                TransportOrderId = transportOrderId
            },
            ct);
    }

    /// <summary>
    /// Downloads a specific CMR document version
    /// after verifying the user's access rights.
    /// </summary>
    [HttpGet("{documentId:int}/download")]
    public async Task<IActionResult> Download(
        int transportOrderId,
        int documentId,
        CancellationToken ct)
    {
        var document = await sender.Send(
            new DownloadCmrDocumentQuery
            {
                TransportOrderId = transportOrderId,
                DocumentId = documentId
            },
            ct);

        // Prevent browsers from interpreting the file as another MIME type.
        Response.Headers["X-Content-Type-Options"] = "nosniff";

        // FileStreamResult disposes the stream after the response completes.
        return File(
            document.Content,
            document.ContentType,
            document.FileName);
    }

    /// <summary>
    /// Returns an authorized inline preview of a JPEG or PNG document.
    /// Other supported formats must be downloaded.
    /// </summary>
    [HttpGet("{documentId:int}/preview")]
    public async Task<IActionResult> Preview(
        int transportOrderId,
        int documentId,
        CancellationToken ct)
    {
        var document = await sender.Send(
            new DownloadCmrDocumentQuery
            {
                TransportOrderId = transportOrderId,
                DocumentId = documentId
            },
            ct);

        // Restrict inline previews to supported image formats.
        if (document.ContentType is not
            ("image/jpeg" or "image/png"))
        {
            await document.Content.DisposeAsync();

            return StatusCode(
                StatusCodes.Status415UnsupportedMediaType,
                new
                {
                    message =
                        "Pregled je dostupan samo za JPG i PNG dokumente."
                });
        }

        Response.Headers["X-Content-Type-Options"] = "nosniff";

        Response.Headers["Content-Disposition"] = "inline";

        // Return the image without an attachment file name.
        return File(
            document.Content,
            document.ContentType);
    }
}
