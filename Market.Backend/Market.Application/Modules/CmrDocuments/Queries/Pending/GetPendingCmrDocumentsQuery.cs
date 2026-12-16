namespace Market.Application.Modules.CmrDocuments.Queries.Pending;

public sealed record GetPendingCmrDocumentsQuery : IRequest<List<PendingCmrDocumentDto>>;
