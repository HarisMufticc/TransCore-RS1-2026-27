namespace Market.Application.Modules.CmrDocuments.Commands.Accept;

public sealed class AcceptCmrDocumentCommand : IRequest
{
    [JsonIgnore]
    public int TransportOrderId { get; set; }

    [JsonIgnore]
    public int DocumentId { get; set; }
}
