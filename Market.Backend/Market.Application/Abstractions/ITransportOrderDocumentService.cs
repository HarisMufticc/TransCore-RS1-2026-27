using Market.Application.Modules.TransportOrders.Queries.GetById;

namespace Market.Application.Abstractions;

public interface ITransportOrderDocumentService
{
    byte[] GenerateQrCode(string orderUrl);
    byte[] GeneratePdf(GetTransportOrderByIdQueryDto order, string companyName, byte[] qrCode);
}
