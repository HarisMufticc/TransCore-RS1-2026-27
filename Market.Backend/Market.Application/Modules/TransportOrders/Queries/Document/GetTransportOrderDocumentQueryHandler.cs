using Market.Application.Modules.TransportOrders.Queries.GetById;
using Market.Domain.Entities.Settings;
using Market.Shared.Options;
using Microsoft.Extensions.Options;

namespace Market.Application.Modules.TransportOrders.Queries.Document;

public sealed class GetTransportOrderDocumentQueryHandler(
    IAppDbContext ctx,
    IAppCurrentUser user,
    ISender sender,
    IOptions<FrontendOptions> frontend,
    ITransportOrderDocumentService documents)
    : IRequestHandler<GetTransportOrderDocumentQuery, byte[]>
{
    public async Task<byte[]> Handle(GetTransportOrderDocumentQuery request, CancellationToken ct)
    {
        if (!user.IsAuthenticated || user.UserId is null)
            throw new MarketUnauthorizedException("Korisnik nije autentifikovan.");
        if (!user.IsOwner && !user.IsDispatcher)
            throw new MarketForbiddenException("Nemate ovlaštenje za preuzimanje dokumenta.");

        if (request.QrOnly)
        {
            if (!await ctx.TransportOrders.AnyAsync(x => x.Id == request.Id && !x.IsDeleted, ct))
                throw new MarketNotFoundException("Transportni nalog nije pronađen.");

            return documents.GenerateQrCode(OrderUrl(request.Id));
        }

        var order = await sender.Send(new GetTransportOrderByIdQuery { Id = request.Id }, ct);
        var company = await ctx.CompanySettings.AsNoTracking()
            .Where(x => x.Id == CompanySettingsEntity.Constraints.SingletonId && !x.IsDeleted)
            .Select(x => x.Name).SingleOrDefaultAsync(ct);

        var qr = documents.GenerateQrCode(OrderUrl(order.Id));
        return documents.GeneratePdf(order, string.IsNullOrWhiteSpace(company)
            ? "Naziv firme nije evidentiran" : company, qr);
    }

    private string OrderUrl(int id)
    {
        // Only the configured frontend origin and base path may appear in the QR code.
        if (!Uri.TryCreate(frontend.Value.BaseUrl, UriKind.Absolute, out var baseUri)
            || baseUri.Scheme is not ("http" or "https") || baseUri.UserInfo.Length != 0
            || baseUri.Query.Length != 0 || baseUri.Fragment.Length != 0)
            throw new MarketConflictException("Adresa aplikacije za QR kod nije ispravno podešena.");

        return $"{baseUri.AbsoluteUri.TrimEnd('/')}/qr/transport-orders/{id}";
    }
}
