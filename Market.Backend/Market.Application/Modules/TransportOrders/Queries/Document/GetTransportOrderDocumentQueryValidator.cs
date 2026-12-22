namespace Market.Application.Modules.TransportOrders.Queries.Document;

public sealed class GetTransportOrderDocumentQueryValidator : AbstractValidator<GetTransportOrderDocumentQuery>
{
    public GetTransportOrderDocumentQueryValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0)
            .WithMessage("ID transportnog naloga mora biti veći od nule.");
    }
}
