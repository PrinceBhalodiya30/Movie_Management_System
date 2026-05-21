using MovieManagementBackend.DTOs;

namespace MovieManagementBackend.Services;

public interface IWatchlistService
{
    Task<IEnumerable<WatchlistDto>> GetUserWatchlistAsync(int userId);
    Task<bool> AddToWatchlistAsync(int userId, int movieId);
    Task<bool> RemoveFromWatchlistAsync(int userId, int movieId);
    Task<bool> IsInWatchlistAsync(int userId, int movieId);
}
