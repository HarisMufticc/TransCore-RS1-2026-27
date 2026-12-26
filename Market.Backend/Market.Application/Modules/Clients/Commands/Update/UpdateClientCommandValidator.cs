using Market.Domain.Entities.Transport;

namespace Market.Application.Modules.Clients.Commands.Update;

public sealed class UpdateClientCommandValidator
    : AbstractValidator<UpdateClientCommand>
{
    public UpdateClientCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("ID klijenta mora biti veći od nule.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Naziv klijenta je obavezan.")
            .MaximumLength(ClientEntity.Constraints.NameMaxLength)
            .WithMessage("Naziv može sadržavati najviše {MaxLength} znakova.");

        RuleFor(x => x.TaxNumber)
            .MaximumLength(ClientEntity.Constraints.TaxNumberMaxLength)
            .WithMessage("Porezni broj može sadržavati najviše {MaxLength} znakova.");

        RuleFor(x => x.ContactPerson)
            .MaximumLength(ClientEntity.Constraints.ContactPersonMaxLength)
            .WithMessage("Kontakt osoba može sadržavati najviše {MaxLength} znakova.");

        RuleFor(x => x.Email)
            .MaximumLength(ClientEntity.Constraints.EmailMaxLength)
            .WithMessage("Email može sadržavati najviše {MaxLength} znakova.");

        RuleFor(x => x.Email)
            .Must(value => string.IsNullOrWhiteSpace(value) || ContactValidation.IsEmail(value))
            .WithMessage("Email adresa nije ispravna.");

        RuleFor(x => x.PhoneNumber)
            .Must(value => string.IsNullOrWhiteSpace(value) || ContactValidation.IsPhone(value))
            .WithMessage("Broj telefona nije ispravan.")
            .MaximumLength(ClientEntity.Constraints.PhoneNumberMaxLength)
            .WithMessage("Telefon može sadržavati najviše {MaxLength} znakova.");

        RuleFor(x => x.Address)
            .MaximumLength(ClientEntity.Constraints.AddressMaxLength)
            .WithMessage("Adresa može sadržavati najviše {MaxLength} znakova.");

        RuleFor(x => x.City)
            .MaximumLength(ClientEntity.Constraints.CityMaxLength)
            .WithMessage("Grad može sadržavati najviše {MaxLength} znakova.");

        RuleFor(x => x.Country)
            .MaximumLength(ClientEntity.Constraints.CountryMaxLength)
            .WithMessage("Država može sadržavati najviše {MaxLength} znakova.");
    }
}