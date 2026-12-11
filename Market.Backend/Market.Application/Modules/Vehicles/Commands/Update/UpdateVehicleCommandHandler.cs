using Market.Domain.Enums;
using Market.Application.Modules.Vehicles.Common;

namespace Market.Application.Modules.Vehicles.Commands.Update;

public sealed class UpdateVehicleCommandHandler(
    IAppDbContext ctx,
    ITransactionService transactionService)
    : IRequestHandler<UpdateVehicleCommand>
{
    public async Task Handle(
        UpdateVehicleCommand request,
        CancellationToken ct)
    {
        await transactionService.ExecuteSerializableAsync(
            token => UpdateAsync(request, token),
            ct);
    }

    private async Task UpdateAsync(
        UpdateVehicleCommand request,
        CancellationToken ct)
    {
        var vehicle = await ctx.Vehicles
            .FirstOrDefaultAsync(x =>
                x.Id == request.Id &&
                !x.IsDeleted, ct)
            ?? throw new MarketNotFoundException(
                "Vozilo nije pronađeno.");

        var registrationPlate =
            request.RegistrationPlate.Trim().ToUpperInvariant();

        var brand = request.Brand.Trim();
        var model = request.Model.Trim();

        var plateExists = await ctx.Vehicles.AnyAsync(x =>
            !x.IsDeleted &&
            x.Id != request.Id &&
            x.RegistrationPlate.ToUpper() ==
                registrationPlate, ct);

        if (plateExists)
        {
            throw new MarketConflictException(
                "Vozilo s ovom registarskom oznakom već postoji.");
        }

        if (vehicle.IsEnabled && !request.IsEnabled)
        {
            // Completed orders still block deactivation
            // until they are closed.
            var hasUnfinishedOrders =
                await ctx.TransportOrders.AnyAsync(x =>
                    !x.IsDeleted &&
                    x.VehicleId == vehicle.Id &&
                    (
                        x.Status == TransportOrderStatus.Assigned ||
                        x.Status == TransportOrderStatus.InProgress ||
                        x.Status == TransportOrderStatus.Completed
                    ), ct);

            if (hasUnfinishedOrders)
            {
                throw new MarketConflictException(
                    "Vozilo s nezavršenim transportnim nalozima " +
                    "nije moguće deaktivirati.");
            }
        }

        if (request.RegistrationExpiryDate < vehicle.RegistrationExpiryDate)
        {
            // Only the latest active transport end is needed to validate coverage.
            var latestPlannedEnd = await ctx.TransportOrders
                .Where(x =>
                    !x.IsDeleted &&
                    x.VehicleId == vehicle.Id &&
                    (
                        x.Status == TransportOrderStatus.Assigned ||
                        x.Status == TransportOrderStatus.InProgress
                    ))
                .MaxAsync(x => (DateTime?)x.PlannedEndAtUtc, ct);

            if (latestPlannedEnd.HasValue &&
                !VehicleRegistrationRules.IsValidForTransport(
                    request.RegistrationExpiryDate, latestPlannedEnd.Value))
            {
                throw new MarketConflictException(
                    "Registraciju nije moguće skratiti jer ne bi važila " +
                    "do završetka postojećih aktivnih transportnih naloga.");
            }
        }

        vehicle.RegistrationPlate = registrationPlate;
        vehicle.Brand = brand;
        vehicle.Model = model;
        vehicle.RegistrationExpiryDate =
            request.RegistrationExpiryDate;

        vehicle.IsEnabled = request.IsEnabled;

        await ctx.SaveChangesAsync(ct);
    }
}