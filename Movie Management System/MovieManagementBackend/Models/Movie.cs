using System;
using System.Collections.Generic;

namespace MovieManagementBackend.Models;

public partial class Movie
{
    public int MovieId { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public DateOnly? ReleaseDate { get; set; }

    public int? Duration { get; set; }

    public string? Language { get; set; }

    public decimal? Rating { get; set; }

    public string? PosterUrl { get; set; }

    public decimal Price { get; set; }

    public int Stock { get; set; }

    public int CategoryId { get; set; }

    public string? ImdbId { get; set; }

    public decimal? ImdbRating { get; set; }

    public string? ImdbVotes { get; set; }

    public string? Director { get; set; }

    public string? Writer { get; set; }

    public string? Country { get; set; }

    public string? Awards { get; set; }

    public string? Metascore { get; set; }

    public string? Rated { get; set; }

    public string? TrailerUrl { get; set; }

    public virtual ICollection<BookingItem> BookingItems { get; set; } = new List<BookingItem>();

    public virtual Category Category { get; set; } = null!;

    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

    public virtual ICollection<Watchlist> Watchlists { get; set; } = new List<Watchlist>();

    public virtual ICollection<Actor> Actors { get; set; } = new List<Actor>();

    public virtual ICollection<Showtime> Showtimes { get; set; } = new List<Showtime>();
}
