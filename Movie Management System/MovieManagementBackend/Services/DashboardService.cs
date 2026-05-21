using Microsoft.EntityFrameworkCore;
using MovieManagementBackend.DTOs;
using MovieManagementBackend.Models;

namespace MovieManagementBackend.Services;

public class DashboardService : IDashboardService
{
    private readonly MovieManagementDbContext _context;

    public DashboardService(MovieManagementDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardDto> GetDashboardStatsAsync()
    {
        var dto = new DashboardDto();

        dto.TotalMovies = await _context.Movies.CountAsync();
        dto.TotalUsers = await _context.Users.CountAsync();
        dto.TotalBookings = await _context.Bookings.CountAsync();
        dto.TotalRevenue = await _context.Bookings.SumAsync(b => b.TotalAmount);
        dto.TotalActors = await _context.Actors.CountAsync();
        dto.TotalCategories = await _context.Categories.CountAsync();

        // Daily Revenue (Last 7 Days)
        var sevenDaysAgo = DateTime.UtcNow.Date.AddDays(-6);
        var dailyRev = await _context.Bookings
            .Where(b => b.BookingDate >= sevenDaysAgo)
            .GroupBy(b => b.BookingDate.Date)
            .Select(g => new { Date = g.Key, Revenue = g.Sum(x => x.TotalAmount) })
            .ToListAsync();

        for (int i = 0; i < 7; i++)
        {
            var date = sevenDaysAgo.AddDays(i);
            dto.DailyRevenue[date.ToString("MMM dd")] = dailyRev.FirstOrDefault(r => r.Date == date)?.Revenue ?? 0;
        }

        // Status Distribution
        dto.StatusDistribution = await _context.Bookings
            .GroupBy(b => b.PaymentStatus)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Status, x => x.Count);

        dto.LowStockMovies = await _context.Movies
            .Where(m => m.Stock < 5)
            .Select(m => new LowStockMovieDto { MovieId = m.MovieId, Title = m.Title, Stock = m.Stock })
            .ToListAsync();

        dto.RecentBookings = await _context.Bookings
            .Include(b => b.User)
            .OrderByDescending(b => b.BookingDate)
            .Take(10)
            .Select(b => new RecentBookingDto {
                BookingId = b.BookingId,
                UserName = b.User.FullName,
                BookingDate = b.BookingDate,
                TotalAmount = b.TotalAmount,
                Status = b.PaymentStatus
            })
            .ToListAsync();

        dto.TopMovies = await _context.BookingItems
            .GroupBy(bi => new { bi.MovieId, bi.Movie.Title })
            .Select(g => new TopMovieDto {
                MovieId = g.Key.MovieId,
                Title = g.Key.Title,
                TotalBooked = g.Sum(x => x.Quantity)
            })
            .OrderByDescending(t => t.TotalBooked)
            .Take(5)
            .ToListAsync();

        return dto;
    }
}
