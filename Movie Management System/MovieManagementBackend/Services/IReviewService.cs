using MovieManagementBackend.DTOs;

namespace MovieManagementBackend.Services;

public interface IReviewService
{
    Task<ReviewDto> AddReviewAsync(int userId, ReviewCreateDto createDto);
    Task<IEnumerable<ReviewDto>> GetByMovieAsync(int movieId, int? userId = null);
    Task<bool> DeleteReviewAsync(int reviewId, int userId, string userRole);
    Task<bool> ToggleLikeAsync(int reviewId, int userId);
}
