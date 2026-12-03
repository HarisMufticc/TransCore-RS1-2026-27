using Market.Domain.Entities.Transport;

namespace Market.Application.Modules.Clients.Commands.Create;

public sealed class CreateClientCommandHandler(IAppDbContext ctx)
    : IRequestHandler<CreateClientCommand, int>
{
    public async Task<int> Handle(
        CreateClientCommand request,
        CancellationToken ct)
    {
        var name = request.Name.Trim();
        var taxNumber = request.TaxNumber?.Trim();

        // Check whether a client with the same name already exists.
        var nameExists = await ctx.Clients
            .AnyAsync(x => x.Name.ToLower() == name.ToLower(), ct);

        if (nameExists)
        {
            throw new MarketConflictException(
                "Klijent s ovim nazivom već postoji.");
        }

        // Check tax number uniqueness when provided.
        if (!string.IsNullOrWhiteSpace(taxNumber))
        {
            var taxNumberExists = await ctx.Clients
                .AnyAsync(x => x.TaxNumber != null && x.TaxNumber.ToLower() == taxNumber.ToLower(), ct);

            if (taxNumberExists)
            {
                throw new MarketConflictException(
                    "Klijent s ovim poreznim brojem već postoji.");
            }
        }

        // Create a new client entity.
        var client = new ClientEntity
        {
            Name = name,
            TaxNumber = string.IsNullOrWhiteSpace(taxNumber)
                ? null
                : taxNumber,
            ContactPerson = string.IsNullOrWhiteSpace(request.ContactPerson) ? null : request.ContactPerson.Trim(),
            Email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim(),
            PhoneNumber = string.IsNullOrWhiteSpace(request.PhoneNumber) ? null : request.PhoneNumber.Trim(),
            Address = string.IsNullOrWhiteSpace(request.Address) ? null : request.Address.Trim(),
            City = string.IsNullOrWhiteSpace(request.City) ? null : request.City.Trim(),
            Country = string.IsNullOrWhiteSpace(request.Country) ? null : request.Country.Trim()
        };

        ctx.Clients.Add(client);

        await ctx.SaveChangesAsync(ct);

        return client.Id;
    }
}