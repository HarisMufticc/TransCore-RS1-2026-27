using Limits = Market.Domain.Entities.Settings.CompanySettingsEntity.Constraints;

namespace Market.Application.Modules.Settings.Commands.UpdateCompany;

public sealed class UpdateCompanySettingsCommandValidator : AbstractValidator<UpdateCompanySettingsCommand>
{
    public UpdateCompanySettingsCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Naziv firme je obavezan.")
            .MaximumLength(Limits.NameMaxLength).WithMessage("Naziv može imati najviše {MaxLength} znakova.");

        RuleFor(x => x.Address)
            .NotEmpty().WithMessage("Adresa je obavezna.")
            .MaximumLength(Limits.AddressMaxLength).WithMessage("Adresa može imati najviše {MaxLength} znakova.");

        RuleFor(x => x.PhoneNumber).Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Telefon je obavezan.")
            .MaximumLength(Limits.PhoneNumberMaxLength).WithMessage("Telefon može imati najviše {MaxLength} znakova.")
            .Must(ContactValidation.IsPhone).WithMessage("Broj telefona nije ispravan.");

        RuleFor(x => x.Email).Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("E-mail adresa je obavezna.")
            .MaximumLength(Limits.EmailMaxLength).WithMessage("E-mail može imati najviše {MaxLength} znakova.")
            .Must(ContactValidation.IsEmail).WithMessage("E-mail adresa nije ispravna.");
    }
}
