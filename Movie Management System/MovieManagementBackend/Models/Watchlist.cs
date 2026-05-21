using System;
using System.Collections.Generic;

namespace MovieManagementBackend.Models;

public partial class Watchlist
{
    public int WatchlistId { get; set; }

    public int UserId { get; set; }

    public int MovieId { get; set; }

    public DateTime? AddedAt { get; set; }

    public virtual Movie Movie { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
