namespace MovieManagementBackend.DTOs;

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