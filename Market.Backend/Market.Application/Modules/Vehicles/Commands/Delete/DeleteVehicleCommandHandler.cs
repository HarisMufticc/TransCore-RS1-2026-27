namespace Market.Application.Modules.Vehicles.Commands.Delete;

public sealed class DeleteVehicleCommandHandler(
    IAppDbContext ctx,
    ITransactionService transactionService)
    : IRequestHandler<DeleteVehicleCommand, Unit>
{
    public async Task<Unit> Handle(
        DeleteVehicleCommand request,
        CancellationToken ct)
    {
        await transactionService.ExecuteSerializableAsync(
            token => DeleteAsync(request, token),
            ct);

        return Unit.Value;
    }

    private async Task DeleteAsync(
        DeleteVehicleCommand request,
        CancellationToken ct)
    {
        var vehicle = await ctx.Vehicles
            .FirstOrDefaultAsync(x =>
                x.Id == request.Id &&
                !x.IsDeleted, ct)
            ?? throw new MarketNotFoundException(
                "Vozilo nije pronađeno.");

        // Historical references protect the vehicle
        // even when they are soft-deleted.
        var hasOrders = await ctx.TransportOrders
            .IgnoreQueryFilters()
            .AnyAsync(x => x.VehicleId == vehicle.Id, ct);

        var hasAssignmentHistory =
            await ctx.TransportAssignmentHistories
                .IgnoreQueryFilters()
                .AnyAsync(x => x.VehicleId == vehicle.Id, ct);

        var hasNotifications = await ctx.Notifications
            .IgnoreQueryFilters()
            .AnyAsync(x => x.VehicleId == vehicle.Id, ct);

        if (hasOrders ||
            hasAssignmentHistory ||
            hasNotifications)
        {
            throw new MarketConflictException(
                "Vozilo s povezanim transportnim nalozima, " +
                "historijom dodjela ili obavijestima " +
                "nije moguće obrisati.");
        }

        // DatabaseContext converts Remove
        // into an audited soft delete.
        ctx.Vehicles.Remove(vehicle);

        await ctx.SaveChangesAsync(ct);
    }
}