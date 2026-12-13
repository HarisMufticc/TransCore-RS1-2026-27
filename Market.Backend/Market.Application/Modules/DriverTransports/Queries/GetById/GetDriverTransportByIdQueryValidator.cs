namespace Market.Application.Modules.DriverTransports.Queries.GetById;

public sealed class GetDriverTransportByIdQueryValidator : AbstractValidator<GetDriverTransportByIdQuery>
{
    public GetDriverTransportByIdQueryValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage("ID transportnog naloga mora biti veći od nule.");
    }
}
