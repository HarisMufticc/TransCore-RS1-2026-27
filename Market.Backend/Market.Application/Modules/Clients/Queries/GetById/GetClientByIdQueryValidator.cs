namespace Market.Application.Modules.Clients.Queries.GetById;

public sealed class GetClientByIdQueryValidator
    : AbstractValidator<GetClientByIdQuery>
{
    public GetClientByIdQueryValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("ID klijenta mora biti veći od nule.");
    }
}