namespace Market.Application.Modules.Clients.Queries.GetById;

public sealed class GetClientByIdQueryHandler(IAppDbContext ctx)
    : IRequestHandler<GetClientByIdQuery, GetClientByIdQueryDto>
{
    public async Task<GetClientByIdQueryDto> Handle(
        GetClientByIdQuery request,
        CancellationToken ct)
    {
        var client = await ctx.Clients
            .AsNoTracking()
            .Where(x => x.Id == request.Id)
            .Select(x => new GetClientByIdQueryDto
            {
                Id = x.Id,
                Name = x.Name,
                TaxNumber = x.TaxNumber,
                ContactPerson = x.ContactPerson,
                Email = x.Email,
                PhoneNumber = x.PhoneNumber,
                Address = x.Address,
                City = x.City,
                Country = x.Country
            })
            .FirstOrDefaultAsync(ct);

        // Reject the request if the client does not exist.
        if (client == null)
        {
            throw new MarketNotFoundException(
                "Klijent nije pronađen.");
        }

        return client;
    }
}