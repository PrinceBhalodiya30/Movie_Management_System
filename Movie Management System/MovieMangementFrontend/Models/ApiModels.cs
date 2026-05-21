namespace MovieMangementFrontend.Models;

public class UserDto
{
    public int UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class UserProfileDto
{
    public int UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public int TotalBookings { get; set; }
    public int TotalReviews { get; set; }
    public decimal TotalSpent { get; set; }
}

public class UpdateProfileDto
{
    public string FullName { get; set; } = string.Empty;
}

public class ChangePasswordDto
{
    public string CurrentPassword { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
}
public class RegisterDto { public string FullName { get; set; } = null!; public string Email { get; set; } = null!; public string Password { get; set; } = null!; }
public class LoginDto { public string Email { get; set; } = null!; public string Password { get; set; } = null!; }
public class AuthResponseDto { public string Token { get; set; } = null!; public UserDto User { get; set; } = null!; }

public class CategoryDto { public int CategoryId { get; set; } public string Name { get; set; } = null!; public string? Description { get; set; } }
public class ActorDto { public int ActorId { get; set; } public string Name { get; set; } = null!; public string? Bio { get; set; } public string? ProfileImageUrl { get; set; } }
public class ShowtimeDto { public int ShowtimeId { get; set; } public int MovieId { get; set; } public DateTime StartTime { get; set; } public string TheaterName { get; set; } = null!; public int AvailableSeats { get; set; } }
public class SeatDto { public int SeatId { get; set; } public int ShowtimeId { get; set; } public string SeatNumber { get; set; } = null!; public string Row { get; set; } = null!; public bool IsAvailable { get; set; } }

public class MovieDto 
{ 
    public int MovieId { get; set; } 
    public string Title { get; set; } = null!; 
    public string? Description { get; set; } 
    public DateOnly? ReleaseDate { get; set; } 
    public int? Duration { get; set; } 
    public string? Language { get; set; } 
    public decimal? Rating { get; set; } 
    public string? PosterUrl { get; set; } 
    public string? ImdbId { get; set; }
    public decimal? ImdbRating { get; set; }
    public string? ImdbVotes { get; set; }
    public string? Director { get; set; }
    public string? Writer { get; set; }
    public string? Country { get; set; }
    public string? Awards { get; set; }
    public string? Metascore { get; set; }
    public string? Rated { get; set; }
    public decimal Price { get; set; } 
    public int Stock { get; set; } 
    public string? TrailerUrl { get; set; }
    public int CategoryId { get; set; } 
    public string? CategoryName { get; set; } 
    public List<ActorDto> Actors { get; set; } = new();
}

public class MovieCreateDto 
{ 
    public string Title { get; set; } = null!; 
    public string? Description { get; set; } 
    public DateOnly? ReleaseDate { get; set; } 
    public int? Duration { get; set; } 
    public string? Language { get; set; } 
    public string? PosterUrl { get; set; } 
    public string? ImdbId { get; set; }
    public decimal? ImdbRating { get; set; }
    public string? ImdbVotes { get; set; }
    public string? Director { get; set; }
    public string? Writer { get; set; }
    public string? Country { get; set; }
    public string? Awards { get; set; }
    public string? Metascore { get; set; }
    public string? Rated { get; set; }
    public decimal Price { get; set; } 
    public int Stock { get; set; } 
    public int CategoryId { get; set; } 
    public string? TrailerUrl { get; set; }
}

public class MovieUpdateDto 
{ 
    public string Title { get; set; } = null!; 
    public string? Description { get; set; } 
    public DateOnly? ReleaseDate { get; set; } 
    public int? Duration { get; set; } 
    public string? Language { get; set; } 
    public string? PosterUrl { get; set; } 
    public string? ImdbId { get; set; }
    public decimal? ImdbRating { get; set; }
    public string? ImdbVotes { get; set; }
    public string? Director { get; set; }
    public string? Writer { get; set; }
    public string? Country { get; set; }
    public string? Awards { get; set; }
    public string? Metascore { get; set; }
    public string? Rated { get; set; }
    public decimal Price { get; set; } 
    public int Stock { get; set; } 
    public int CategoryId { get; set; } 
    public string? TrailerUrl { get; set; }
}

public class ReviewDto { public int ReviewId { get; set; } public int Rating { get; set; } public string? Comment { get; set; } public DateTime CreatedAt { get; set; } public int UserId { get; set; } public string? UserName { get; set; } public int MovieId { get; set; } public int LikesCount { get; set; } public bool IsLikedByCurrentUser { get; set; } }
public class ReviewCreateDto { public int Rating { get; set; } public string? Comment { get; set; } public int MovieId { get; set; } }

public class WatchlistDto
{
    public int WatchlistId { get; set; }
    public int UserId { get; set; }
    public int MovieId { get; set; }
    public string? MovieTitle { get; set; }
    public string? PosterUrl { get; set; }
    public string? CategoryName { get; set; }
    public decimal? Rating { get; set; }
    public DateTime AddedAt { get; set; }
}

public class DashboardDto
{
    public int TotalMovies { get; set; }
    public int TotalUsers { get; set; }
    public int TotalBookings { get; set; }
    public decimal TotalRevenue { get; set; }
    public Dictionary<string, decimal> DailyRevenue { get; set; } = new();
    public Dictionary<string, int> StatusDistribution { get; set; } = new();
    public int TotalActors { get; set; }
    public int TotalCategories { get; set; }
    public List<TopMovieDto> TopMovies { get; set; } = new();
    public List<RecentBookingDto> RecentBookings { get; set; } = new();
    public List<LowStockMovieDto> LowStockMovies { get; set; } = new();
}

public class TopMovieDto { public int MovieId { get; set; } public string Title { get; set; } = string.Empty; public int TotalBooked { get; set; } }
public class RecentBookingDto { public int BookingId { get; set; } public string UserName { get; set; } = string.Empty; public DateTime BookingDate { get; set; } public decimal TotalAmount { get; set; } public string Status { get; set; } = string.Empty; }
public class LowStockMovieDto { public int MovieId { get; set; } public string Title { get; set; } = string.Empty; public int Stock { get; set; } }

public class BookingDto { public int BookingId { get; set; } public DateTime BookingDate { get; set; } public decimal TotalAmount { get; set; } public string PaymentStatus { get; set; } = null!; public int UserId { get; set; } public List<BookingItemDto> Items { get; set; } = new(); public string? PromoCode { get; set; } }
public class BookingItemDto { public int BookingItemId { get; set; } public int Quantity { get; set; } public decimal Price { get; set; } public int MovieId { get; set; } public string? MovieTitle { get; set; } public int? ShowtimeId { get; set; } public string? SeatNumber { get; set; } }
public class BookingCreateDto { public List<BookingItemCreateDto> Items { get; set; } = new(); }
public class BookingItemCreateDto { public int MovieId { get; set; } public int Quantity { get; set; } public int? ShowtimeId { get; set; } public string? SeatNumber { get; set; } }

public class PagedResponse<T> { public IEnumerable<T> Data { get; set; } = Enumerable.Empty<T>(); public int TotalCount { get; set; } public int PageNumber { get; set; } public int PageSize { get; set; } public int TotalPages { get; set; } }

public class PromoCodeDto
{
    public int PromoCodeId { get; set; }
    public string Code { get; set; } = null!;
    public int DiscountPercentage { get; set; }
    public DateTime ExpiryDate { get; set; }
    public int? UsageLimit { get; set; }
    public int CurrentUsage { get; set; }
    public bool IsActive { get; set; }
}

public class PromoCodeCreateDto
{
    public string Code { get; set; } = null!;
    public int DiscountPercentage { get; set; }
    public DateTime ExpiryDate { get; set; }
    public int? UsageLimit { get; set; }
}

public class RevenueStatDto
{
    public DateTime Date { get; set; }
    public decimal Revenue { get; set; }
    public int BookingCount { get; set; }
}
