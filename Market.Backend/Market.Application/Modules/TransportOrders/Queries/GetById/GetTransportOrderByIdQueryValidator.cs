namespace Market.Application.Modules.TransportOrders.Queries.GetById;

public sealed class GetTransportOrderByIdQueryValidator : AbstractValidator<GetTransportOrderByIdQuery>
{
    public GetTransportOrderByIdQueryValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0)
            .WithMessage("ID transportnog naloga mora biti veći od nule.");
    }
}
