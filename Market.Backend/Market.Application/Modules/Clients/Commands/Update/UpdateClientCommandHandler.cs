namespace Market.Application.Modules.Clients.Commands.Update;

public sealed class UpdateClientCommandHandler(IAppDbContext ctx)
    : IRequestHandler<UpdateClientCommand>
{
    public async Task Handle(
        UpdateClientCommand request,
        CancellationToken ct)
    {
        // Find the existing client.
        var client = await ctx.Clients
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (client == null)
        {
            throw new MarketNotFoundException(
                "Klijent nije pronađen.");
        }

        var name = request.Name.Trim();
        var taxNumber = request.TaxNumber?.Trim();

        // Check whether another client uses the same name.
        var nameExists = await ctx.Clients
            .AnyAsync(x =>
                x.Id != request.Id &&
                x.Name.ToLower() == name.ToLower(), ct);

        if (nameExists)
        {
            throw new MarketConflictException(
                "Klijent s ovim nazivom već postoji.");
        }

        // Check whether another client uses the same tax number.
        if (!string.IsNullOrWhiteSpace(taxNumber))
        {
            var taxNumberExists = await ctx.Clients
                .AnyAsync(x =>
                    x.Id != request.Id &&
                    x.TaxNumber != null && x.TaxNumber.ToLower() == taxNumber.ToLower(), ct);

            if (taxNumberExists)
            {
                throw new MarketConflictException(
                    "Klijent s ovim poreznim brojem već postoji.");
            }
        }

        // Update the existing client.
        client.Name = name;

        client.TaxNumber = string.IsNullOrWhiteSpace(taxNumber)
            ? null
            : taxNumber;

        client.ContactPerson = string.IsNullOrWhiteSpace(request.ContactPerson) ? null : request.ContactPerson.Trim();
        client.Email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim();
        client.PhoneNumber = string.IsNullOrWhiteSpace(request.PhoneNumber) ? null : request.PhoneNumber.Trim();
        client.Address = string.IsNullOrWhiteSpace(request.Address) ? null : request.Address.Trim();
        client.City = string.IsNullOrWhiteSpace(request.City) ? null : request.City.Trim();
        client.Country = string.IsNullOrWhiteSpace(request.Country) ? null : request.Country.Trim();

        // Persist the changes.
        await ctx.SaveChangesAsync(ct);
    }
}