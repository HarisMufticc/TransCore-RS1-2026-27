using Market.Application.Modules.CmrDocuments.Common;
using Market.Domain.Entities.Documents;

namespace Market.Application.Modules.CmrDocuments.Commands.Upload;

/// <summary>
/// Validates the input data required for a CMR document submission.
/// </summary>
public sealed class UploadCmrDocumentCommandValidator
    : AbstractValidator<UploadCmrDocumentCommand>
{
    public UploadCmrDocumentCommandValidator()
    {
        RuleFor(x => x.TransportOrderId)
            .GreaterThan(0)
            .WithMessage(
                "ID transportnog naloga mora biti veći od nule.");

        RuleFor(x => x.FileSizeBytes)
            .GreaterThan(0)
            .WithMessage(
                "Datoteka ne može biti prazna.")
            .LessThanOrEqualTo(
                CmrDocumentEntity.Constraints.MaxFileSizeBytes)
            .WithMessage(
                "Maksimalna veličina datoteke je 10 MB.");

        RuleFor(x => x.Content)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage(
                "CMR dokument je obavezan.")
            .Must(content =>
                content.CanRead && content.CanSeek)
            .WithMessage(
                "Sadržaj datoteke nije moguće pročitati.")
            .Must((command, content) =>
                content.Length == command.FileSizeBytes &&
                content.Length > 0)
            .WithMessage(
                "Veličina datoteke ne odgovara njenom sadržaju.");

        RuleFor(x => x)
            .Custom((command, context) =>
            {
                string extension;

                // Reuse the existing file name and extension rules.
                try
                {
                    extension = CmrFileValidationRules
                        .GetValidatedExtension(
                            command.OriginalFileName);
                }
                catch (ArgumentException ex)
                {
                    context.AddFailure(
                        nameof(command.OriginalFileName),
                        ex.Message);

                    return;
                }

                // Validate the declared MIME type against the extension.
                try
                {
                    CmrFileValidationRules.ValidateContentType(
                        extension,
                        command.ContentType);
                }
                catch (ArgumentException ex)
                {
                    context.AddFailure(
                        nameof(command.ContentType),
                        ex.Message);
                }
            });
    }
}