using System;

namespace MovieManagementBackend.Models;

public class ReviewLike
{
    public int ReviewLikeId { get; set; }
    public int ReviewId { get; set; }
    public int UserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public virtual Review Review { get; set; } = null!;
    public virtual User User { get; set; } = null!;
}
