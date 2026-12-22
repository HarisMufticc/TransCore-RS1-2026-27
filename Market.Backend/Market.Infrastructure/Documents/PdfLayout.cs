using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Market.Infrastructure.Documents;

internal static class PdfLayout
{
    internal const string Ink = "#173248";
    internal const string Accent = "#006D68";

    public static byte[] Render(string company, string title, Action<IContainer> content)
        => Document.Create(document => document.Page(page =>
        {
            page.Size(PageSizes.A4);
            page.Margin(40);
            page.DefaultTextStyle(style => style.FontFamily("Lato").FontSize(11).FontColor(Ink));
            page.Header().BorderTop(4).BorderColor(Accent).PaddingTop(12).Row(row =>
            {
                row.RelativeItem().Text(company).Bold().FontSize(13);
                row.ConstantItem(100).AlignRight().Text("TransCore").Bold().FontColor(Accent);
            });
            page.Content().PaddingVertical(20).Column(column =>
            {
                column.Item().PaddingBottom(18).Text(title).FontSize(24).Bold();
                column.Item().Element(content);
            });
            page.Footer().BorderTop(1).BorderColor("#CFDCE2").PaddingTop(8).Row(row =>
            {
                row.RelativeItem().Text(title).FontSize(9);
                row.AutoItem().Text(text =>
                {
                    text.DefaultTextStyle(style => style.FontSize(9));
                    text.Span("Stranica ");
                    text.CurrentPageNumber();
                    text.Span(" / ");
                    text.TotalPages();
                });
            });
        })).GeneratePdf();
}
