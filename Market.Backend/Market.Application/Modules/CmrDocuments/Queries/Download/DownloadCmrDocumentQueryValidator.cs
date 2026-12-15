namespace Market.Application.Modules.CmrDocuments.Queries.Download;

/// <summary>
/// Validates the identifiers required to retrieve a CMR document.
/// </summary>
public sealed class DownloadCmrDocumentQueryValidator
    : AbstractValidator<DownloadCmrDocumentQuery>
{
    public DownloadCmrDocumentQueryValidator()
    {
        RuleFor(x => x.TransportOrderId)
            .GreaterThan(0)
            .WithMessage(
                "ID transportnog naloga mora biti veći od nule.");

        RuleFor(x => x.DocumentId)
            .GreaterThan(0)
            .WithMessage(
                "ID CMR dokumenta mora biti veći od nule.");
    }
}