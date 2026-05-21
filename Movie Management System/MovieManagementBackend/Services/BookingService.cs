using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using MovieManagementBackend.DTOs;
using MovieManagementBackend.Models;

namespace MovieManagementBackend.Services;

public class BookingService : IBookingService
{
    private readonly MovieManagementDbContext _context;
    private readonly Microsoft.AspNetCore.SignalR.IHubContext<MovieManagementBackend.Hubs.NotificationHub> _hubContext;

    public BookingService(MovieManagementDbContext context, Microsoft.AspNetCore.SignalR.IHubContext<MovieManagementBackend.Hubs.NotificationHub> hubContext)
    {
        _context = context;
        _hubContext = hubContext;
    }

    public async Task<BookingDto> CreateBookingAsync(int userId, BookingCreateDto createDto)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var booking = new Booking
            {
                UserId = userId,
                BookingDate = DateTime.UtcNow,
                PaymentStatus = "Pending",
                TotalAmount = 0 // Calculated below
            };

            decimal total = 0;
            decimal discount = 0;

            if (!string.IsNullOrEmpty(createDto.PromoCode))
            {
                var promo = await _context.PromoCodes
                    .FirstOrDefaultAsync(p => p.Code == createDto.PromoCode && p.IsActive && p.ExpiryDate > DateTime.UtcNow);
                
                if (promo != null && (promo.UsageLimit == null || promo.CurrentUsage < promo.UsageLimit))
                {
                    discount = (decimal)promo.DiscountPercentage / 100;
                    promo.CurrentUsage++;
                    booking.PromoCodeId = promo.PromoCodeId;
                }
            }

            foreach (var itemDto in createDto.Items)
            {
                var movie = await _context.Movies.FindAsync(itemDto.MovieId);
                if (movie == null || movie.Stock < itemDto.Quantity)
                    throw new Exception($"Movie {itemDto.MovieId} is out of stock or not found.");

                // Handle Seats if Showtime provided
                if (itemDto.ShowtimeId.HasValue && !string.IsNullOrEmpty(itemDto.SeatNumber))
                {
                    var seats = itemDto.SeatNumber.Split(',');
                    foreach (var sNum in seats)
                    {
                        var seatNumTrimmed = sNum.Trim();
                        var seat = await _context.Seats
                            .FirstOrDefaultAsync(s => s.ShowtimeId == itemDto.ShowtimeId && s.SeatNumber == seatNumTrimmed);
                        
                        if (seat == null || !seat.IsAvailable)
                            throw new Exception($"Seat {sNum} is not available for this showtime.");
                        
                        seat.IsAvailable = false;
                    }
                }

                // Decrease stock
                movie.Stock -= itemDto.Quantity;

                var bookingItem = new BookingItem
                {
                    MovieId = movie.MovieId,
                    Quantity = itemDto.Quantity,
                    Price = movie.Price,
                    ShowtimeId = itemDto.ShowtimeId,
                    SeatNumber = itemDto.SeatNumber
                };

                total += movie.Price * itemDto.Quantity;
                booking.BookingItems.Add(bookingItem);
            }

            booking.TotalAmount = total * (1 - discount);

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            var result = await GetBookingByIdAsync(booking.BookingId);
            
            // Trigger Notification
            await _hubContext.Clients.All.SendAsync("ReceiveNotification", "System", $"New booking created: #{result.BookingId} for Rs.{result.TotalAmount:F2}");

            return result;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<PagedResponse<BookingDto>> GetMyBookingsAsync(int userId, BookingQueryParameters parameters)
    {
        var query = _context.Bookings.Where(b => b.UserId == userId).AsQueryable();
        query = ApplyBookingFilters(query, parameters);

        var totalCount = await query.CountAsync();
        var bookings = await MapToDto(query)
            .Skip((parameters.PageNumber - 1) * parameters.PageSize)
            .Take(parameters.PageSize)
            .ToListAsync();

        return new PagedResponse<BookingDto>
        {
            Data = bookings,
            TotalCount = totalCount,
            PageNumber = parameters.PageNumber,
            PageSize = parameters.PageSize
        };
    }

    public async Task<PagedResponse<BookingDto>> GetAllBookingsAsync(BookingQueryParameters parameters)
    {
        var query = _context.Bookings.AsQueryable();
        query = ApplyBookingFilters(query, parameters);

        var totalCount = await query.CountAsync();
        var bookings = await MapToDto(query)
            .Skip((parameters.PageNumber - 1) * parameters.PageSize)
            .Take(parameters.PageSize)
            .ToListAsync();

        return new PagedResponse<BookingDto>
        {
            Data = bookings,
            TotalCount = totalCount,
            PageNumber = parameters.PageNumber,
            PageSize = parameters.PageSize
        };
    }

    private IQueryable<Booking> ApplyBookingFilters(IQueryable<Booking> query, BookingQueryParameters parameters)
    {
        if (!string.IsNullOrWhiteSpace(parameters.Status))
            query = query.Where(b => b.PaymentStatus == parameters.Status);

        if (parameters.StartDate.HasValue)
            query = query.Where(b => b.BookingDate >= parameters.StartDate.Value);

        if (parameters.EndDate.HasValue)
            query = query.Where(b => b.BookingDate <= parameters.EndDate.Value);

        return query.OrderByDescending(b => b.BookingDate);
    }

    public async Task<BookingDto?> UpdateStatusAsync(int bookingId, string status)
    {
        var booking = await _context.Bookings.FindAsync(bookingId);
        if (booking == null) return null;

        booking.PaymentStatus = status;
        await _context.SaveChangesAsync();

        var result = await GetBookingByIdAsync(bookingId);
        await _hubContext.Clients.All.SendAsync("ReceiveNotification", "System", $"Booking #{bookingId} status updated to: {status}");
        
        return result;
    }

    public async Task<bool> CancelBookingAsync(int bookingId, int userId)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var booking = await _context.Bookings
                .Include(b => b.BookingItems)
                .FirstOrDefaultAsync(b => b.BookingId == bookingId && b.UserId == userId);

            if (booking == null || booking.PaymentStatus != "Pending")
                return false;

            booking.PaymentStatus = "Cancelled";

            // Restore Stock
            foreach (var item in booking.BookingItems)
            {
                var movie = await _context.Movies.FindAsync(item.MovieId);
                if (movie != null)
                {
                    movie.Stock += item.Quantity;
                }
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            await _hubContext.Clients.All.SendAsync("ReceiveNotification", "System", $"Booking #{bookingId} has been cancelled.");

            return true;
        }
        catch
        {
            await transaction.RollbackAsync();
            return false;
        }
    }

    public async Task<IEnumerable<RevenueStatDto>> GetRevenueStatsAsync(int days = 7)
    {
        var startDate = DateTime.UtcNow.Date.AddDays(-days);
        
        var stats = await _context.Bookings
            .Where(b => b.BookingDate >= startDate && b.PaymentStatus != "Cancelled")
            .GroupBy(b => b.BookingDate.Date)
            .Select(g => new RevenueStatDto
            {
                Date = g.Key,
                Revenue = g.Sum(b => b.TotalAmount),
                BookingCount = g.Count()
            })
            .OrderBy(s => s.Date)
            .ToListAsync();

        return stats;
    }

    private async Task<BookingDto> GetBookingByIdAsync(int id)
    {
        return await MapToDto(_context.Bookings.Where(b => b.BookingId == id)).FirstAsync();
    }

    private IQueryable<BookingDto> MapToDto(IQueryable<Booking> query)
    {
        return query
            .Include(b => b.BookingItems)
            .ThenInclude(bi => bi.Movie)
            .Select(b => new BookingDto
            {
                BookingId = b.BookingId,
                BookingDate = b.BookingDate,
                TotalAmount = b.TotalAmount,
                PaymentStatus = b.PaymentStatus,
                UserId = b.UserId,
                PromoCode = b.PromoCode != null ? b.PromoCode.Code : null,
                Items = b.BookingItems.Select(bi => new BookingItemDto
                {
                    BookingItemId = bi.BookingItemId,
                    Quantity = bi.Quantity,
                    Price = bi.Price,
                    MovieId = bi.MovieId,
                    MovieTitle = bi.Movie.Title,
                    ShowtimeId = bi.ShowtimeId,
                    SeatNumber = bi.SeatNumber
                }).ToList()
            });
    }
}