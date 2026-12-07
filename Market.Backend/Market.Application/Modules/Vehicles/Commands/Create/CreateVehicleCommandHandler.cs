using Market.Domain.Entities.Transport;

namespace Market.Application.Modules.Vehicles.Commands.Create;

public sealed class CreateVehicleCommandHandler(IAppDbContext ctx)
    : IRequestHandler<CreateVehicleCommand, int>
{
    public async Task<int> Handle(CreateVehicleCommand request, CancellationToken ct)
    {
        var registrationPlate = request.RegistrationPlate.Trim().ToUpperInvariant();
        var brand = request.Brand.Trim();
        var model = request.Model.Trim();

        var plateExists = await ctx.Vehicles.AnyAsync(x =>
            !x.IsDeleted && x.RegistrationPlate.ToUpper() == registrationPlate, ct);

        if (plateExists)
            throw new MarketConflictException("Vozilo s ovom registarskom oznakom već postoji.");

        var vehicle = new VehicleEntity
        {
            RegistrationPlate = registrationPlate,
            Brand = brand,
            Model = model,
            RegistrationExpiryDate = request.RegistrationExpiryDate,
            IsEnabled = true
        };

        ctx.Vehicles.Add(vehicle);
        await ctx.SaveChangesAsync(ct);
        return vehicle.Id;
    }
}
