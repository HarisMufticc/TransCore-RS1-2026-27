namespace Market.Application.Modules.Drivers.Commands.Delete;

public sealed class DeleteDriverCommandHandler(
    IAppDbContext ctx,
    ITransactionService transactionService)
    : IRequestHandler<DeleteDriverCommand, Unit>
{
    public async Task<Unit> Handle(
        DeleteDriverCommand request,
        CancellationToken ct)
    {
        await transactionService.ExecuteSerializableAsync(
            token => DeleteAsync(request, token),
            ct);

        return Unit.Value;
    }

    private async Task DeleteAsync(
        DeleteDriverCommand request,
        CancellationToken ct)
    {
        var driver = await ctx.Drivers
            .FirstOrDefaultAsync(x =>
                x.Id == request.Id &&
                !x.IsDeleted, ct)
            ?? throw new MarketNotFoundException(
                "Vozač nije pronađen.");

        if (driver.UserId != null)
        {
            throw new MarketConflictException(
                "Prije brisanja vozača potrebno je odvojiti " +
                "povezani korisnički račun.");
        }

        // Include historical records even
        // when they are soft-deleted.
        var hasOrders = await ctx.TransportOrders
            .IgnoreQueryFilters()
            .AnyAsync(x => x.DriverId == driver.Id, ct);

        var hasAssignmentHistory =
            await ctx.TransportAssignmentHistories
                .IgnoreQueryFilters()
                .AnyAsync(x => x.DriverId == driver.Id, ct);

        if (hasOrders || hasAssignmentHistory)
        {
            throw new MarketConflictException(
                "Vozača s povezanim transportnim nalozima " +
                "ili historijom dodjela nije moguće obrisati.");
        }

        // DatabaseContext converts Remove
        // into an audited soft delete.
        ctx.Drivers.Remove(driver);

        await ctx.SaveChangesAsync(ct);
    }
}