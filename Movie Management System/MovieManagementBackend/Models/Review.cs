using System;
using System.Collections.Generic;

namespace MovieManagementBackend.Models;

public partial class Review
{
    public int ReviewId { get; set; }

    public int Rating { get; set; }

    public string? Comment { get; set; }

    public DateTime CreatedAt { get; set; }

    public int UserId { get; set; }

    public int MovieId { get; set; }

    public virtual Movie Movie { get; set; } = null!;

    public virtual User User { get; set; } = null!;

    public virtual ICollection<ReviewLike> ReviewLikes { get; set; } = new List<ReviewLike>();
}
