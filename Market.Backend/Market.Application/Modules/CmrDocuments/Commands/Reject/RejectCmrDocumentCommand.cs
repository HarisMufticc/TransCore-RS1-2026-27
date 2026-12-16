namespace Market.Application.Modules.CmrDocuments.Commands.Reject;

public sealed class RejectCmrDocumentCommand : IRequest
{
    [JsonIgnore]
    public int TransportOrderId { get; set; }

    [JsonIgnore]
    public int DocumentId { get; set; }

    public string? RejectionReason { get; init; }
}
