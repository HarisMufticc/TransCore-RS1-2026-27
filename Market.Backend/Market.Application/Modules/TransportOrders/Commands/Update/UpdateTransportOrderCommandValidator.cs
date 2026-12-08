using Market.Domain.Entities.Transport;

namespace Market.Application.Modules.TransportOrders.Commands.Update;

public sealed class UpdateTransportOrderCommandValidator
    : AbstractValidator<UpdateTransportOrderCommand>
{
    public UpdateTransportOrderCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0)
            .WithMessage("ID transportnog naloga mora biti veći od nule.");

        // Client
        RuleFor(x => x.ClientId)
            .GreaterThan(0)
            .WithMessage("Potrebno je odabrati klijenta.");

        // Cargo
        RuleFor(x => x.CargoDescription)
            .NotEmpty()
            .WithMessage("Opis tereta je obavezan.")
            .MaximumLength(
                TransportOrderEntity.Constraints.CargoDescriptionMaxLength)
            .WithMessage("Opis tereta može sadržavati najviše {MaxLength} znakova.");

        // Addresses
        RuleFor(x => x.LoadingAddress)
            .NotEmpty()
            .WithMessage("Mjesto utovara je obavezno.")
            .MaximumLength(
                TransportOrderEntity.Constraints.LoadingAddressMaxLength)
            .WithMessage("Mjesto utovara može sadržavati najviše {MaxLength} znakova.");

        RuleFor(x => x.UnloadingAddress)
            .NotEmpty()
            .WithMessage("Mjesto istovara je obavezno.")
            .MaximumLength(
                TransportOrderEntity.Constraints.UnloadingAddressMaxLength)
            .WithMessage("Mjesto istovara može sadržavati najviše {MaxLength} znakova.");

        // Loading coordinates
        RuleFor(x => x.LoadingLatitude)
            .InclusiveBetween(-90m, 90m)
            .WithMessage("Geografska širina utovara mora biti između -90 i 90.")
            .When(x => x.LoadingLatitude.HasValue);

        RuleFor(x => x.LoadingLongitude)
            .InclusiveBetween(-180m, 180m)
            .WithMessage("Geografska dužina utovara mora biti između -180 i 180.")
            .When(x => x.LoadingLongitude.HasValue);

        RuleFor(x => x.LoadingLongitude)
            .Must((command, longitude) =>
                command.LoadingLatitude.HasValue == longitude.HasValue)
            .WithMessage("Potrebno je unijeti obje koordinate mjesta utovara.");

        // Unloading coordinates
        RuleFor(x => x.UnloadingLatitude)
            .InclusiveBetween(-90m, 90m)
            .WithMessage("Geografska širina istovara mora biti između -90 i 90.")
            .When(x => x.UnloadingLatitude.HasValue);

        RuleFor(x => x.UnloadingLongitude)
            .InclusiveBetween(-180m, 180m)
            .WithMessage("Geografska dužina istovara mora biti između -180 i 180.")
            .When(x => x.UnloadingLongitude.HasValue);

        RuleFor(x => x.UnloadingLongitude)
            .Must((command, longitude) =>
                command.UnloadingLatitude.HasValue == longitude.HasValue)
            .WithMessage("Potrebno je unijeti obje koordinate mjesta istovara.");

        // Planned start
        RuleFor(x => x.PlannedStartAtUtc)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Planirani početak transporta je obavezan.")
            .Must(date => date.Kind == DateTimeKind.Utc)
            .WithMessage("Planirani početak mora biti dostavljen u UTC formatu.");

        // Planned end
        RuleFor(x => x.PlannedEndAtUtc)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Planirani završetak transporta je obavezan.")
            .Must(date => date.Kind == DateTimeKind.Utc)
            .WithMessage("Planirani završetak mora biti dostavljen u UTC formatu.")
            .GreaterThan(x => x.PlannedStartAtUtc)
            .WithMessage("Planirani završetak mora biti nakon planiranog početka.")
            .When(x => x.PlannedStartAtUtc != default,
                ApplyConditionTo.CurrentValidator);

        // Agreed price
        RuleFor(x => x.AgreedPrice)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("Dogovorena cijena transporta je obavezna.")
            .GreaterThanOrEqualTo(0m)
            .WithMessage("Dogovorena cijena ne može biti negativna.")
            .PrecisionScale(
                TransportOrderEntity.Constraints.MoneyPrecision,
                TransportOrderEntity.Constraints.MoneyScale,
                true)
            .WithMessage("Cijena može imati najviše 16 cijelih i 2 decimalne cifre.");

        // Notes
        RuleFor(x => x.Notes)
            .MaximumLength(
                TransportOrderEntity.Constraints.NotesMaxLength)
            .WithMessage("Napomena može sadržavati najviše {MaxLength} znakova.");
    }
}