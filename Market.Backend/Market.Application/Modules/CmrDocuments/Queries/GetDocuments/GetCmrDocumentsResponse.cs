using Market.Domain.Enums;

namespace Market.Application.Modules.CmrDocuments.Queries.GetDocuments;

/// <summary>
/// Represents the metadata of a single CMR document version.
/// Internal storage information is not exposed to the client.
/// </summary>
public sealed class GetCmrDocumentsResponse
{
    public int Id { get; init; }

    public int TransportOrderId { get; init; }

    public int VersionNumber { get; init; }

    public string OriginalFileName { get; init; } = string.Empty;

    public string ContentType { get; init; } = string.Empty;

    public long FileSizeBytes { get; init; }

    public int UploadedByUserId { get; init; }

    public string UploadedByName { get; init; } = string.Empty;

    public DateTime UploadedAtUtc { get; init; }

    public CmrReviewStatus ReviewStatus { get; init; }

    public int? ReviewedByUserId { get; init; }

    public string? ReviewedByName { get; init; }

    public DateTime? ReviewedAtUtc { get; init; }

    public string? RejectionReason { get; init; }

    public bool IsLatestVersion { get; init; }
}