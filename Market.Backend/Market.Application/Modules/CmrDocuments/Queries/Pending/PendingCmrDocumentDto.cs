namespace Market.Application.Modules.CmrDocuments.Queries.Pending;

public sealed record PendingCmrDocumentDto(
    int Id, int TransportOrderId, int VersionNumber, string OriginalFileName,
    DateTime UploadedAtUtc, string UploadedByName);
