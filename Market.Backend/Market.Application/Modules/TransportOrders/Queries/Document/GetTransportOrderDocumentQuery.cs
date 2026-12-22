namespace Market.Application.Modules.TransportOrders.Queries.Document;

public sealed record GetTransportOrderDocumentQuery(int Id, bool QrOnly) : IRequest<byte[]>;
