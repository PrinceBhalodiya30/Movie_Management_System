using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using MovieManagementBackend.DTOs;

namespace MovieManagementBackend.Services;

public class InvoiceService : IInvoiceService
{
    public InvoiceService()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public byte[] GenerateInvoicePdf(BookingDto booking)
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(1, Unit.Inch);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontSize(11).FontFamily("Helvetica"));

                page.Header().Row(row =>
                {
                    row.RelativeItem().Column(col =>
                    {
                        col.Item().Text("CINEMANAGE").FontSize(28).SemiBold().FontColor(Colors.Amber.Medium);
                        col.Item().Text("Premium Movie Experience").FontSize(10).Italic();
                    });

                    row.RelativeItem().AlignRight().Column(col =>
                    {
                        col.Item().Text($"INVOICE #{booking.BookingId:D6}").FontSize(20).SemiBold();
                        col.Item().Text($"Date: {booking.BookingDate:MMM dd, yyyy HH:mm}");
                    });
                });

                page.Content().PaddingVertical(25).Column(col =>
                {
                    col.Item().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).PaddingBottom(5).Text("BOOKING DETAILS").SemiBold();
                    
                    col.Item().PaddingTop(10).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(3);
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                        });

                        table.Header(header =>
                        {
                            header.Cell().Text("Movie Tile").SemiBold();
                            header.Cell().AlignRight().Text("Quantity").SemiBold();
                            header.Cell().AlignRight().Text("Unit Price").SemiBold();
                            header.Cell().AlignRight().Text("Total").SemiBold();
                        });

                        foreach (var item in booking.Items)
                        {
                            table.Cell().PaddingVertical(5).Text(item.MovieTitle);
                            table.Cell().PaddingVertical(5).AlignRight().Text(item.Quantity.ToString());
                            table.Cell().PaddingVertical(5).AlignRight().Text($"Rs.{item.Price:F2}");
                            table.Cell().PaddingVertical(5).AlignRight().Text($"Rs.{(item.Quantity * item.Price):F2}");
                        }
                    });

                    col.Item().AlignRight().PaddingTop(20).Column(innerCol =>
                    {
                        innerCol.Item().Text($"Grand Total: Rs.{booking.TotalAmount:F2}").FontSize(14).SemiBold().FontColor(Colors.Amber.Medium);
                        innerCol.Item().Text($"Status: {booking.PaymentStatus}").FontSize(10);
                    });
                });

                page.Footer().AlignCenter().Column(col => {
                    col.Item().Text("Thank you for choosing CINEMANAGE!").FontSize(9).FontColor(Colors.Grey.Medium);
                    col.Item().Text("This is a computer-generated invoice.").FontSize(8).FontColor(Colors.Grey.Lighten1);
                });
            });
        });

        return document.GeneratePdf();
    }
}
