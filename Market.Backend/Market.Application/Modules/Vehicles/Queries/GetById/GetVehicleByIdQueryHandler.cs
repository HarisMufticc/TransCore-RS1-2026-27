namespace Market.Application.Modules.Vehicles.Queries.GetById;

public sealed class GetVehicleByIdQueryHandler(IAppDbContext ctx, TimeProvider timeProvider)
    : IRequestHandler<GetVehicleByIdQuery, GetVehicleByIdQueryDto>
{
    public async Task<GetVehicleByIdQueryDto> Handle(GetVehicleByIdQuery request, CancellationToken ct)
    {
        // Resolve Sarajevo's calendar date once; registration remains valid through today.
        var timeZone = TimeZoneInfo.FindSystemTimeZoneById(
            OperatingSystem.IsWindows() ? "Central European Standard Time" : "Europe/Sarajevo");
        var today = DateOnly.FromDateTime(
            TimeZoneInfo.ConvertTime(timeProvider.GetUtcNow(), timeZone).DateTime);

        var vehicle = await ctx.Vehicles.AsNoTracking()
            .Where(x => x.Id == request.Id && !x.IsDeleted)
            .Select(x => new GetVehicleByIdQueryDto
            {
                Id = x.Id,
                RegistrationPlate = x.RegistrationPlate,
                Brand = x.Brand,
                Model = x.Model,
                RegistrationExpiryDate = x.RegistrationExpiryDate,
                IsEnabled = x.IsEnabled,
                IsRegistrationExpired = x.RegistrationExpiryDate < today
            })
            .FirstOrDefaultAsync(ct);

        return vehicle ?? throw new MarketNotFoundException("Vozilo nije pronađeno.");
    }
}
