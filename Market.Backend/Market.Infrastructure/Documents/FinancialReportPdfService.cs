using System.Globalization;
using Market.Application.Abstractions;
using Market.Application.Modules.FinancialOverview.Queries.GetById;
using Market.Application.Modules.FinancialOverview.Queries.Report;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;

namespace Market.Infrastructure.Documents;

internal sealed class FinancialReportPdfService(TimeProvider clock) : IFinancialReportPdfService
{
    private static readonly CultureInfo Bosnian = CultureInfo.GetCultureInfo("bs-BA");
    private static readonly TimeZoneInfo Sarajevo = TimeZoneInfo.FindSystemTimeZoneById("Europe/Sarajevo");

    public byte[] GenerateOrder(string company, GetFinancialOverviewResponse report)
    {
        var order = report.Order;
        return PdfLayout.Render(company, $"Finansijski izvještaj · nalog #{order.TransportOrderId}", body =>
            body.Column(column =>
            {
                column.Spacing(12);
                Period(column, "Datum nastanka troškova", report.DateFrom, report.DateTo);
                column.Item().Text(order.ClientName).Bold().FontSize(14);
                column.Item().Text($"{order.LoadingAddress} → {order.UnloadingAddress}");
                column.Item().Text($"Planirani početak: {LocalStart(order.PlannedStartAtUtc):dd.MM.yyyy. HH:mm} (Sarajevo)");

                column.Item().ShowEntire().Table(table =>
                {
                    table.ColumnsDefinition(c =>
                    {
                        c.RelativeColumn(1.6f);
                        c.RelativeColumn();
                        c.RelativeColumn();
                        c.RelativeColumn();
                    });
                    Header(table, 3, "Obuhvat", "Cijena", "Troškovi", "Rezultat");
                    Cell(table, "Cijeli nalog");
                    Amounts(table, order.AgreedPrice, order.TotalExpenses, order.FinancialResult);
                    Cell(table, "Odabrani period");
                    Amounts(table, order.AgreedPrice, report.FilteredTotalExpenses, report.FilteredFinancialResult);
                });
                column.Item().Text("Za odabrani period od pune cijene naloga oduzeti su samo troškovi nastali u tom periodu.").FontSize(10);

                if (report.Expenses.Count == 0)
                {
                    column.Item().Text("Nema evidentiranih troškova u odabranom periodu.");
                    return;
                }

                column.Item().Table(table =>
                {
                    table.ColumnsDefinition(c =>
                    {
                        c.ConstantColumn(76);
                        c.RelativeColumn(2);
                        c.RelativeColumn(3);
                        c.ConstantColumn(108);
                    });
                    Header(table, 1, "Datum", "Kategorija", "Opis troška", "Iznos");
                    foreach (var expense in report.Expenses)
                    {
                        Cell(table, expense.ExpenseDate.ToString("dd.MM.yyyy."));
                        Cell(table, expense.CategoryName);
                        Cell(table, expense.Description);
                        Amount(table, expense.Amount);
                    }
                });
            }));
    }

    public byte[] GenerateSummary(string company, FinancialSummaryReport report)
        => PdfLayout.Render(company, "Zbirni finansijski izvještaj", body => body.Column(column =>
        {
            column.Spacing(12);
            Period(column, "Planirani početak transporta", report.DateFrom, report.DateTo);
            var client = report.ClientId is int id
                ? $"Klijent #{id} {report.Orders.FirstOrDefault()?.ClientName}" : "Svi klijenti";
            column.Item().Text($"{client} · Broj naloga: {report.Orders.Count}").SemiBold();
            column.Item().Text("Uključeni su svi troškovi odabranih naloga, bez obzira na datum nastanka.").FontSize(10);
            column.Item().ShowEntire().Table(table =>
            {
                table.ColumnsDefinition(c =>
                {
                    c.RelativeColumn();
                    c.RelativeColumn();
                    c.RelativeColumn();
                });
                Header(table, 3, "Dogovorene cijene", "Ukupni troškovi", "Ukupni rezultat");
                Amounts(table, report.TotalAgreedPrice, report.TotalExpenses, report.FinancialResult);
            });
            if (report.Orders.Count == 0)
            {
                column.Item().Text("Nema naloga za odabrani period i filtere.");
                return;
            }

            column.Item().Table(table =>
            {
                table.ColumnsDefinition(c =>
                {
                    c.ConstantColumn(80);
                    c.RelativeColumn(1.4f);
                    c.RelativeColumn();
                    c.RelativeColumn();
                    c.RelativeColumn();
                });
                Header(table, 3, "Nalog / datum", "Klijent", "Cijena", "Troškovi", "Rezultat");
                foreach (var order in report.Orders)
                {
                    Cell(table, $"#{order.TransportOrderId}\n{LocalStart(order.PlannedStartAtUtc):dd.MM.yyyy.}");
                    Cell(table, order.ClientName);
                    Amounts(table, order.AgreedPrice, order.TotalExpenses, order.FinancialResult);
                }
            });
        }));

    private void Period(ColumnDescriptor column, string label, DateOnly from, DateOnly to)
    {
        var generated = TimeZoneInfo.ConvertTime(clock.GetUtcNow(), Sarajevo);
        column.Item().Background("#ECF5F4").Padding(10).Column(info =>
        {
            info.Spacing(4);
            info.Item().Text($"{label}: {from:dd.MM.yyyy.} – {to:dd.MM.yyyy.}").SemiBold();
            info.Item().Text($"Generisano {generated:dd.MM.yyyy. HH:mm} · Sarajevo · Iznosi u BAM").FontSize(9);
        });
    }

    private static DateTime LocalStart(DateTime utc) => TimeZoneInfo.ConvertTimeFromUtc(utc, Sarajevo);

    private static void Header(TableDescriptor table, int numericColumns, params string[] labels)
        => table.Header(header =>
        {
            for (var i = 0; i < labels.Length; i++)
            {
                var cell = header.Cell().Background(PdfLayout.Ink).Padding(6);
                if (i >= labels.Length - numericColumns) cell = cell.AlignRight();
                cell.Text(labels[i]).FontColor("#FFFFFF").FontSize(9).SemiBold();
            }
        });

    private static IContainer BodyCell(TableDescriptor table)
        => table.Cell().BorderBottom(1).BorderColor("#CFDCE2").Padding(6);

    private static void Cell(TableDescriptor table, string text)
        => BodyCell(table).Text(text).FontSize(9);

    private static void Amounts(TableDescriptor table, decimal price, decimal expenses, decimal result)
    {
        Amount(table, price);
        Amount(table, expenses);
        Amount(table, result, true);
    }

    private static void Amount(TableDescriptor table, decimal amount, bool result = false)
        => BodyCell(table).AlignRight().ScaleToFit().Text(amount.ToString("N2", Bosnian) + " BAM")
            .FontSize(9).FontColor(amount < 0 ? "#A12B21" : result ? PdfLayout.Accent : PdfLayout.Ink);
}
