namespace Market.Application.Modules.CmrDocuments.Commands.Accept;

public sealed class AcceptCmrDocumentCommandValidator : AbstractValidator<AcceptCmrDocumentCommand>
{
    public AcceptCmrDocumentCommandValidator()
    {
        RuleFor(x => x.TransportOrderId).GreaterThan(0)
            .WithMessage("ID transportnog naloga mora biti veći od nule.");

        RuleFor(x => x.DocumentId).GreaterThan(0)
            .WithMessage("ID CMR dokumenta mora biti veći od nule.");
    }
}
