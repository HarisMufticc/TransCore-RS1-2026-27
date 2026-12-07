namespace Market.Application.Modules.Vehicles.Queries.GetById;

public sealed class GetVehicleByIdQueryValidator
    : AbstractValidator<GetVehicleByIdQuery>
{
    public GetVehicleByIdQueryValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage("ID vozila mora biti veći od nule.");
    }
}
