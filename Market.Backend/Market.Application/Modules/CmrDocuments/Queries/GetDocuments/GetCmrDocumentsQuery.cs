namespace Market.Application.Modules.CmrDocuments.Queries.GetDocuments;

/// <summary>
/// Represents a request to retrieve CMR document versions
/// associated with a transport order.
/// </summary>
public sealed class GetCmrDocumentsQuery
    : IRequest<List<GetCmrDocumentsResponse>>
{
    public int TransportOrderId { get; set; }
}