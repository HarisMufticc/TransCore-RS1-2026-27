using Market.Domain.Entities.Documents;

namespace Market.Application.Modules.CmrDocuments.Commands.Reject;

public sealed class RejectCmrDocumentCommandValidator : AbstractValidator<RejectCmrDocumentCommand>
{
    public RejectCmrDocumentCommandValidator()
    {
        RuleFor(x => x.TransportOrderId).GreaterThan(0)
            .WithMessage("ID transportnog naloga mora biti veći od nule.");

        RuleFor(x => x.DocumentId).GreaterThan(0)
            .WithMessage("ID CMR dokumenta mora biti veći od nule.");

        RuleFor(x => x.RejectionReason)
            .NotEmpty().WithMessage("Obrazloženje odbijanja je obavezno.")
            .Must(reason => reason == null ||
                reason.Trim().Length <= CmrDocumentEntity.Constraints.RejectionReasonMaxLength)
            .WithMessage("Obrazloženje odbijanja može imati najviše 1000 znakova.");
    }
}
