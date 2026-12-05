using Market.Domain.Entities.Transport;

namespace Market.Application.Modules.Drivers.Commands.Create;

public sealed class CreateDriverCommandValidator
    : AbstractValidator<CreateDriverCommand>
{
    public CreateDriverCommandValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty()
            .MaximumLength(DriverEntity.Constraints.FirstNameMaxLength);

        RuleFor(x => x.LastName)
            .NotEmpty()
            .MaximumLength(DriverEntity.Constraints.LastNameMaxLength);

        RuleFor(x => x.PhoneNumber)
            .MaximumLength(DriverEntity.Constraints.PhoneNumberMaxLength);

        RuleFor(x => x.DrivingLicenseNumber)
            .MaximumLength(
                DriverEntity.Constraints.DrivingLicenseNumberMaxLength);
    }
}