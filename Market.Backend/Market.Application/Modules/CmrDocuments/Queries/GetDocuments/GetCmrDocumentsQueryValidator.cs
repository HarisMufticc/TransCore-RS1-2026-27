namespace Market.Application.Modules.CmrDocuments.Queries.GetDocuments;

/// <summary>
/// Validates the transport order identifier
/// required to retrieve CMR documentation.
/// </summary>
public sealed class GetCmrDocumentsQueryValidator
    : AbstractValidator<GetCmrDocumentsQuery>
{
    public GetCmrDocumentsQueryValidator()
    {
        RuleFor(x => x.TransportOrderId)
            .GreaterThan(0)
            .WithMessage(
                "ID transportnog naloga mora biti veći od nule.");
    }
}