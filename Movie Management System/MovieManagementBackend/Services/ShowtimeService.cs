using Microsoft.EntityFrameworkCore;
using MovieManagementBackend.Models;

namespace MovieManagementBackend.Services;

public interface IShowtimeService
{
    Task<IEnumerable<Showtime>> GetByMovieAsync(int movieId);
    Task<Showtime?> GetByIdAsync(int id);
    Task<IEnumerable<Seat>> GetSeatsAsync(int showtimeId);
    Task<bool> ReserveSeatAsync(int showtimeId, string seatNumber);
}

public class ShowtimeService : IShowtimeService
{
    private readonly MovieManagementDbContext _context;

    public ShowtimeService(MovieManagementDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Showtime>> GetByMovieAsync(int movieId)
    {
        var showtimes = await _context.Showtimes
            .Where(s => s.MovieId == movieId && s.StartTime > DateTime.Now)
            .OrderBy(s => s.StartTime)
            .ToListAsync();

        // Seed if none exist (for demo purposes)
        if (!showtimes.Any())
        {
            await SeedShowtimesAsync(movieId);
            return await GetByMovieAsync(movieId);
        }

        return showtimes;
    }

    public async Task<Showtime?> GetByIdAsync(int id)
    {
        return await _context.Showtimes
            .Include(s => s.Movie)
            .FirstOrDefaultAsync(s => s.ShowtimeId == id);
    }

    public async Task<IEnumerable<Seat>> GetSeatsAsync(int showtimeId)
    {
        var seats = await _context.Seats
            .Where(s => s.ShowtimeId == showtimeId)
            .ToListAsync();

        if (!seats.Any())
        {
            await SeedSeatsAsync(showtimeId);
            return await GetSeatsAsync(showtimeId);
        }

        return seats;
    }

    public async Task<bool> ReserveSeatAsync(int showtimeId, string seatNumber)
    {
        var seat = await _context.Seats
            .FirstOrDefaultAsync(s => s.ShowtimeId == showtimeId && s.SeatNumber == seatNumber);

        if (seat == null || !seat.IsAvailable) return false;

        seat.IsAvailable = false;
        await _context.SaveChangesAsync();
        return true;
    }

    private async Task SeedShowtimesAsync(int movieId)
    {
        var now = DateTime.Now;
        var showtimes = new List<Showtime>
        {
            new Showtime { MovieId = movieId, StartTime = now.AddHours(2), TheaterName = "Premium Hall", AvailableSeats = 50 },
            new Showtime { MovieId = movieId, StartTime = now.AddHours(5), TheaterName = "Main Screen", AvailableSeats = 100 },
            new Showtime { MovieId = movieId, StartTime = now.AddDays(1).AddHours(14), TheaterName = "Dolby Atmos Hall", AvailableSeats = 80 }
        };

        _context.Showtimes.AddRange(showtimes);
        await _context.SaveChangesAsync();
    }

    private async Task SeedSeatsAsync(int showtimeId)
    {
        var seats = new List<Seat>();
        string[] rows = { "A", "B", "C", "D", "E" };
        for (int r = 0; r < rows.Length; r++)
        {
            for (int i = 1; i <= 10; i++)
            {
                seats.Add(new Seat 
                { 
                    ShowtimeId = showtimeId, 
                    Row = rows[r], 
                    SeatNumber = $"{rows[r]}{i}", 
                    IsAvailable = true 
                });
            }
        }
        _context.Seats.AddRange(seats);
        await _context.SaveChangesAsync();
    }
}
