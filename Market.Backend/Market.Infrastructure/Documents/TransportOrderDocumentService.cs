using Market.Application.Abstractions;
using Market.Application.Modules.TransportOrders.Queries.GetById;
using Market.Domain.Enums;
using QRCoder;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;

namespace Market.Infrastructure.Documents;

internal sealed class TransportOrderDocumentService : ITransportOrderDocumentService
{
    private static readonly TimeZoneInfo Sarajevo = TimeZoneInfo.FindSystemTimeZoneById("Europe/Sarajevo");

    public byte[] GenerateQrCode(string orderUrl)
    {
        using var data = QRCodeGenerator.GenerateQrCode(orderUrl, QRCodeGenerator.ECCLevel.M);
        using var code = new PngByteQRCode(data);
        return code.GetGraphic(10);
    }

    public byte[] GeneratePdf(GetTransportOrderByIdQueryDto order, string companyName, byte[] qrCode)
        => PdfLayout.Render(companyName, $"Transportni nalog #{order.Id}", body => body.Column(column =>
        {
            column.Spacing(18);
            column.Item().Background("#ECF5F4").Padding(14).Row(row =>
            {
                row.RelativeItem(2).Element(c => Field(c, "Klijent", order.ClientName));
                row.ConstantItem(16);
                row.RelativeItem().Element(c => Field(c, "Status naloga", StatusLabel(order.Status)));
            });
            column.Item().Element(c => Field(c, "Opis tereta", order.CargoDescription));
            column.Item().BorderVertical(1).BorderColor("#CFDCE2").Padding(14).Column(route =>
            {
                route.Spacing(14);
                route.Item().Text("Planirana relacija · lokalno vrijeme u Sarajevu").SemiBold();
                route.Item().Element(c => Stop(c, "Utovar", order.LoadingAddress, order.PlannedStartAtUtc));
                route.Item().Element(c => Stop(c, "Istovar", order.UnloadingAddress, order.PlannedEndAtUtc));
            });
            column.Item().ShowEntire().Row(row =>
            {
                row.RelativeItem().Element(c => Field(c, "Vozač", order.DriverFullName ?? "Nije dodijeljen"));
                row.ConstantItem(16);
                var vehicle = order.VehicleId.HasValue
                    ? $"{order.VehicleBrand} {order.VehicleModel} · {order.VehicleRegistrationPlate}"
                    : "Nije dodijeljeno";
                row.RelativeItem().Element(c => Field(c, "Vozilo", vehicle));
            });
            column.Item().ShowEntire().BorderTop(1).BorderColor("#CFDCE2").PaddingTop(12).Row(row =>
            {
                row.ConstantItem(100).Image(qrCode);
                row.RelativeItem().PaddingLeft(12).AlignMiddle().Column(info =>
                {
                    info.Spacing(5);
                    info.Item().Text("Detalji naloga u aplikaciji TransCore").Bold();
                    info.Item().Text("Skenirajte QR kod i prijavite se ovlaštenim računom.").FontSize(10);
                    info.Item().Text("Ovaj dokument ne zamjenjuje CMR tovarni list.").FontSize(9);
                });
            });
        }));

    private static void Stop(IContainer container, string label, string address, DateTime utc)
        => container.Row(row =>
        {
            row.RelativeItem().Element(c => Field(c, label, address));
            var local = TimeZoneInfo.ConvertTimeFromUtc(utc, Sarajevo);
            row.ConstantItem(145).AlignRight().Text(local.ToString("dd.MM.yyyy. HH:mm")).SemiBold();
        });

    private static void Field(IContainer container, string label, string value)
        => container.Column(column =>
        {
            column.Item().Text(label).FontSize(10).SemiBold().FontColor(PdfLayout.Accent);
            column.Item().PaddingTop(4).Text(value);
        });

    private static string StatusLabel(TransportOrderStatus status) => status switch
    {
        TransportOrderStatus.Draft => "Nacrt",
        TransportOrderStatus.Planned => "Planiran",
        TransportOrderStatus.Assigned => "Dodijeljen",
        TransportOrderStatus.InProgress => "U toku",
        TransportOrderStatus.Completed => "Izvršen",
        TransportOrderStatus.Closed => "Zatvoren",
        TransportOrderStatus.Cancelled => "Otkazan",
        _ => "Nepoznat status"
    };
}
