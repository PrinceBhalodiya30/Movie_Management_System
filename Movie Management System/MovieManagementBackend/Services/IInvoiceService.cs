using MovieManagementBackend.DTOs;

namespace MovieManagementBackend.Services;

public interface IInvoiceService
{
    byte[] GenerateInvoicePdf(BookingDto booking);
}
