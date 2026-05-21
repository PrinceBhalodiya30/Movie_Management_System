using Microsoft.EntityFrameworkCore;
using MovieManagementBackend.DTOs;
using MovieManagementBackend.Models;

namespace MovieManagementBackend.Services;

public class WatchlistService : IWatchlistService
{
    private readonly MovieManagementDbContext _context;

    public WatchlistService(MovieManagementDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<WatchlistDto>> GetUserWatchlistAsync(int userId)
    {
        return await _context.Watchlists
            .Include(w => w.Movie)
            .ThenInclude(m => m.Category)
            .Where(w => w.UserId == userId)
            .OrderByDescending(w => w.AddedAt)
            .Select(w => new WatchlistDto
            {
                WatchlistId = w.WatchlistId,
                UserId = w.UserId,
                MovieId = w.MovieId,
                MovieTitle = w.Movie.Title,
                PosterUrl = w.Movie.PosterUrl,
                CategoryName = w.Movie.Category.Name,
                Rating = w.Movie.Rating,
                AddedAt = w.AddedAt ?? DateTime.Now
            })
            .ToListAsync();
    }

    public async Task<bool> AddToWatchlistAsync(int userId, int movieId)
    {
        var existing = await _context.Watchlists.AnyAsync(w => w.UserId == userId && w.MovieId == movieId);
        if (existing) return true;

        var watchlist = new Watchlist
        {
            UserId = userId,
            MovieId = movieId,
            AddedAt = DateTime.Now
        };

        _context.Watchlists.Add(watchlist);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> RemoveFromWatchlistAsync(int userId, int movieId)
    {
        var item = await _context.Watchlists.FirstOrDefaultAsync(w => w.UserId == userId && w.MovieId == movieId);
        if (item == null) return false;

        _context.Watchlists.Remove(item);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> IsInWatchlistAsync(int userId, int movieId)
    {
        return await _context.Watchlists.AnyAsync(w => w.UserId == userId && w.MovieId == movieId);
    }
}
