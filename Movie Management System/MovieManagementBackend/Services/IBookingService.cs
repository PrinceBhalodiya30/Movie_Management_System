using MovieManagementBackend.DTOs;

namespace MovieManagementBackend.Services;

public interface IBookingService
{
    Task<BookingDto> CreateBookingAsync(int userId, BookingCreateDto createDto);
    Task<PagedResponse<BookingDto>> GetMyBookingsAsync(int userId, BookingQueryParameters parameters);
    Task<PagedResponse<BookingDto>> GetAllBookingsAsync(BookingQueryParameters parameters);
    Task<BookingDto?> UpdateStatusAsync(int bookingId, string status);
    Task<bool> CancelBookingAsync(int bookingId, int userId);
    Task<IEnumerable<RevenueStatDto>> GetRevenueStatsAsync(int days = 7);
}
