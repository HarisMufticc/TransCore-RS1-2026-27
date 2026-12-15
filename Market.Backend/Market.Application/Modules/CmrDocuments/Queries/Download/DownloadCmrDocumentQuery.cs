namespace Market.Application.Modules.CmrDocuments.Queries.Download;

/// <summary>
/// Represents a request to retrieve the contents
/// of a specific CMR document version.
/// </summary>
public sealed class DownloadCmrDocumentQuery
    : IRequest<DownloadCmrDocumentResponse>
{
    public int TransportOrderId { get; set; }

    public int DocumentId { get; set; }
}