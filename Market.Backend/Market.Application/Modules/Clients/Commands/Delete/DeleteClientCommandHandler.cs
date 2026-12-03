namespace Market.Application.Modules.Clients.Commands.Delete;

public sealed class DeleteClientCommandHandler(IAppDbContext ctx)
    : IRequestHandler<DeleteClientCommand, Unit>
{
    public async Task<Unit> Handle(DeleteClientCommand request, CancellationToken ct)
    {
        var client = await ctx.Clients.FirstOrDefaultAsync(x => x.Id == request.Id, ct)
            ?? throw new MarketNotFoundException("Klijent nije pronađen.");

        // Historical orders must protect the client even when the orders are soft-deleted.
        if (await ctx.TransportOrders.IgnoreQueryFilters().AnyAsync(x => x.ClientId == client.Id, ct))
            throw new MarketConflictException("Klijenta s povezanim transportnim nalozima nije moguće obrisati.");

        // DatabaseContext converts Remove into an audited soft delete.
        ctx.Clients.Remove(client);
        await ctx.SaveChangesAsync(ct);
        return Unit.Value;
    }
}
