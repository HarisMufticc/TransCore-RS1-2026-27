namespace Market.Application.Modules.Drivers.Queries.GetById;

public sealed class GetDriverByIdQueryValidator
    : AbstractValidator<GetDriverByIdQuery>
{
    public GetDriverByIdQueryValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage("ID vozača mora biti veći od nule.");
    }
}