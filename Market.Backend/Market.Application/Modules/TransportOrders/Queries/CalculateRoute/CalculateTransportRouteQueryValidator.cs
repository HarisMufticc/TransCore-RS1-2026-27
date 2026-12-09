namespace Market.Application.Modules.TransportOrders.Queries.CalculateRoute;

public sealed class CalculateTransportRouteQueryValidator
    : AbstractValidator<CalculateTransportRouteQuery>
{
    public CalculateTransportRouteQueryValidator()
    {
        RuleFor(x => x.LoadingLatitude)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("Geografska širina utovara je obavezna.")
            .InclusiveBetween(-90m, 90m)
            .WithMessage(
                "Geografska širina utovara mora biti između -90 i 90.");

        RuleFor(x => x.LoadingLongitude)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("Geografska dužina utovara je obavezna.")
            .InclusiveBetween(-180m, 180m)
            .WithMessage(
                "Geografska dužina utovara mora biti između -180 i 180.");

        RuleFor(x => x.UnloadingLatitude)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("Geografska širina istovara je obavezna.")
            .InclusiveBetween(-90m, 90m)
            .WithMessage(
                "Geografska širina istovara mora biti između -90 i 90.");

        RuleFor(x => x.UnloadingLongitude)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("Geografska dužina istovara je obavezna.")
            .InclusiveBetween(-180m, 180m)
            .WithMessage(
                "Geografska dužina istovara mora biti između -180 i 180.");
    }
}