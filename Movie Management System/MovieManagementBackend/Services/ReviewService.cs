using Microsoft.EntityFrameworkCore;
using MovieManagementBackend.DTOs;
using MovieManagementBackend.Models;

namespace MovieManagementBackend.Services;

public class ReviewService : IReviewService
{
    private readonly MovieManagementDbContext _context;

    public ReviewService(MovieManagementDbContext context)
    {
        _context = context;
    }

    public async Task<ReviewDto> AddReviewAsync(int userId, ReviewCreateDto createDto)
    {
        // Business Rule: One user can only write one review per movie
        if (await _context.Reviews.AnyAsync(r => r.UserId == userId && r.MovieId == createDto.MovieId))
        {
            throw new Exception("You have already reviewed this movie.");
        }

        var review = new Review
        {
            UserId = userId,
            MovieId = createDto.MovieId,
            Rating = createDto.Rating,
            Comment = createDto.Comment,
            CreatedAt = DateTime.UtcNow
        };

        _context.Reviews.Add(review);
        await _context.SaveChangesAsync();

        return await _context.Reviews
            .Include(r => r.User)
            .Where(r => r.ReviewId == review.ReviewId)
            .Select(r => new ReviewDto
            {
                ReviewId = r.ReviewId,
                Rating = r.Rating,
                Comment = r.Comment,
                CreatedAt = r.CreatedAt,
                UserId = r.UserId,
                UserName = r.User.FullName,
                MovieId = r.MovieId
            }).FirstAsync();
    }

    public async Task<IEnumerable<ReviewDto>> GetByMovieAsync(int movieId, int? userId = null)
    {
        return await _context.Reviews
            .Include(r => r.User)
            .Include(r => r.ReviewLikes)
            .Where(r => r.MovieId == movieId)
            .Select(r => new ReviewDto
            {
                ReviewId = r.ReviewId,
                Rating = r.Rating,
                Comment = r.Comment,
                CreatedAt = r.CreatedAt,
                UserId = r.UserId,
                UserName = r.User.FullName,
                MovieId = r.MovieId,
                LikesCount = r.ReviewLikes.Count,
                IsLikedByCurrentUser = userId.HasValue && r.ReviewLikes.Any(l => l.UserId == userId.Value)
            })
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    public async Task<bool> ToggleLikeAsync(int reviewId, int userId)
    {
        var existing = await _context.ReviewLikes
            .FirstOrDefaultAsync(l => l.ReviewId == reviewId && l.UserId == userId);

        if (existing != null)
        {
            _context.ReviewLikes.Remove(existing);
        }
        else
        {
            _context.ReviewLikes.Add(new ReviewLike { ReviewId = reviewId, UserId = userId });
        }

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteReviewAsync(int reviewId, int userId, string userRole)
    {
        var review = await _context.Reviews.FindAsync(reviewId);
        if (review == null) return false;

        // Only Admin/Manager or the User themselves can delete the review
        if (review.UserId != userId && userRole != "Admin" && userRole != "Manager")
            return false;

        _context.Reviews.Remove(review);
        await _context.SaveChangesAsync();
        return true;
    }
}