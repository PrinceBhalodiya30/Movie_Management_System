namespace MovieManagementBackend.DTOs;

public class ReviewDto
{
    public int ReviewId { get; set; }
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; }
    public int UserId { get; set; }
    public string? UserName { get; set; }
    public int MovieId { get; set; }
    public int LikesCount { get; set; }
    public bool IsLikedByCurrentUser { get; set; }
}

public class ReviewCreateDto
{
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public int MovieId { get; set; }
}