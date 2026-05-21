namespace MovieManagementBackend.DTOs;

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
