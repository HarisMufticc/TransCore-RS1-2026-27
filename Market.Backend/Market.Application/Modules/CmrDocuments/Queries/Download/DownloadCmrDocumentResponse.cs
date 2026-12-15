using System.IO;

namespace Market.Application.Modules.CmrDocuments.Queries.Download;

/// <summary>
/// Contains the document stream and metadata required
/// to construct an authorized file response.
/// </summary>
public sealed class DownloadCmrDocumentResponse
{
    public string FileName { get; init; } = string.Empty;

    public string ContentType { get; init; } = string.Empty;

    public long FileSizeBytes { get; init; }

    // The API layer is responsible for disposing the stream.
    public Stream Content { get; init; } = Stream.Null;
}