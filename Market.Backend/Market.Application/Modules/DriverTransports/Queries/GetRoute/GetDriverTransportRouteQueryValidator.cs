namespace Market.Application.Modules.DriverTransports.Queries.GetRoute;

public sealed class GetDriverTransportRouteQueryValidator : AbstractValidator<GetDriverTransportRouteQuery>
{
    public GetDriverTransportRouteQueryValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage("ID transportnog naloga mora biti veći od nule.");
    }
}
