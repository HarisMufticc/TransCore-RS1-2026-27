
namespace Market.Application.Modules.CmrDocuments.Commands.Upload;

/// <summary>
/// Represents a request to submit a CMR document
/// for a completed transport order.
/// Returns the identifier of the newly created document version.
/// </summary>
public sealed class UploadCmrDocumentCommand : IRequest<int>
{
    // Identifies the transport order associated with the document.
    [JsonIgnore]
    public int TransportOrderId { get; set; }

    public string OriginalFileName { get; init; } = string.Empty;

    public string ContentType { get; init; } = string.Empty;

    public long FileSizeBytes { get; init; }

    // The document stream is provided by the API layer.
    [JsonIgnore]
    public Stream Content { get; init; } = Stream.Null;
}