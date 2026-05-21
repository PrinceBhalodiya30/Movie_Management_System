using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using MovieManagementBackend.DTOs;
using MovieManagementBackend.Models;
using MovieManagementBackend.Helpers;
using System.Text.Json;

namespace MovieManagementBackend.Services;

public class MovieService : IMovieService
{
    private readonly MovieManagementDbContext _context;
    private readonly IMemoryCache _cache;
    private readonly CacheSignal _cacheSignal;

    public MovieService(MovieManagementDbContext context, IMemoryCache cache, CacheSignal cacheSignal)
    {
        _context = context;
        _cache = cache;
        _cacheSignal = cacheSignal;
    }

    public async Task<PagedResponse<MovieDto>> GetAllAsync(MovieQueryParameters queryParams)
    {
        var cacheKey = $"Movies_{JsonSerializer.Serialize(queryParams)}";
        if (_cache.TryGetValue(cacheKey, out PagedResponse<MovieDto>? cachedResult) && cachedResult != null)
        {
            return cachedResult;
        }

        var query = _context.Movies
            .Include(m => m.Category)
            .AsQueryable();

        // 1. Filtering
        if (!string.IsNullOrWhiteSpace(queryParams.Search))
        {
            var search = queryParams.Search.ToLower();
            query = query.Where(m => m.Title.Contains(search) || (m.Description != null && m.Description.Contains(search)));
        }

        if (!string.IsNullOrWhiteSpace(queryParams.Title))
            query = query.Where(m => m.Title.Contains(queryParams.Title));

        if (queryParams.CategoryId.HasValue)
            query = query.Where(m => m.CategoryId == queryParams.CategoryId.Value);

        if (!string.IsNullOrWhiteSpace(queryParams.Language))
            query = query.Where(m => m.Language == queryParams.Language);

        if (queryParams.MinRating.HasValue)
            query = query.Where(m => m.Rating >= queryParams.MinRating.Value);

        if (queryParams.MaxRating.HasValue)
            query = query.Where(m => m.Rating <= queryParams.MaxRating.Value);

        if (queryParams.ActorId.HasValue)
            query = query.Where(m => m.Actors.Any(a => a.ActorId == queryParams.ActorId.Value));

        if (queryParams.MinPrice.HasValue)
            query = query.Where(m => m.Price >= queryParams.MinPrice.Value);

        if (queryParams.MaxPrice.HasValue)
            query = query.Where(m => m.Price <= queryParams.MaxPrice.Value);

        // 2. Sorting
        if (!string.IsNullOrWhiteSpace(queryParams.SortBy))
        {
            bool isDesc = string.Equals(queryParams.SortOrder, "desc", StringComparison.OrdinalIgnoreCase);

            query = queryParams.SortBy.ToLower() switch
            {
                "title" => isDesc ? query.OrderByDescending(m => m.Title) : query.OrderBy(m => m.Title),
                "releasedate" => isDesc ? query.OrderByDescending(m => m.ReleaseDate) : query.OrderBy(m => m.ReleaseDate),
                "rating" => isDesc ? query.OrderByDescending(m => m.Rating) : query.OrderBy(m => m.Rating),
                _ => query.OrderBy(m => m.MovieId)
            };
        }
        else
        {
            // Default sort
            query = query.OrderByDescending(m => m.ReleaseDate);
        }

        // 3. Pagination calculation
        var totalCount = await query.CountAsync();

        // 4. Execution
        var movies = await query
            .Skip((queryParams.PageNumber - 1) * queryParams.PageSize)
            .Take(queryParams.PageSize)
            .Select(m => new MovieDto
            {
                MovieId = m.MovieId,
                Title = m.Title,
                Description = m.Description,
                ReleaseDate = m.ReleaseDate,
                Duration = m.Duration,
                Language = m.Language,
                Rating = m.Rating,
                PosterUrl = m.PosterUrl,
                ImdbId = m.ImdbId,
                ImdbRating = m.ImdbRating,
                ImdbVotes = m.ImdbVotes,
                Director = m.Director,
                Writer = m.Writer,
                Country = m.Country,
                Awards = m.Awards,
                Metascore = m.Metascore,
                Rated = m.Rated,
                Price = m.Price,
                Stock = m.Stock,
                TrailerUrl = m.TrailerUrl,
                CategoryId = m.CategoryId,
                CategoryName = m.Category.Name
            })
            .ToListAsync();

        var result = new PagedResponse<MovieDto>
        {
            Data = movies,
            TotalCount = totalCount,
            PageNumber = queryParams.PageNumber,
            PageSize = queryParams.PageSize
        };

        var cacheOptions = new MemoryCacheEntryOptions()
            .SetAbsoluteExpiration(TimeSpan.FromMinutes(5))
            .AddExpirationToken(_cacheSignal.GetMoviesChangeToken());
        
        _cache.Set(cacheKey, result, cacheOptions);

        return result;
    }

    public async Task<MovieDto?> GetByIdAsync(int id)
    {
        var m = await _context.Movies
            .Include(m => m.Category)
            .Include(m => m.Actors)
            .FirstOrDefaultAsync(m => m.MovieId == id);

        if (m == null) return null;

        return new MovieDto
        {
            MovieId = m.MovieId,
            Title = m.Title,
            Description = m.Description,
            ReleaseDate = m.ReleaseDate,
            Duration = m.Duration,
            Language = m.Language,
            Rating = m.Rating,
            PosterUrl = m.PosterUrl,
            ImdbId = m.ImdbId,
            ImdbRating = m.ImdbRating,
            ImdbVotes = m.ImdbVotes,
            Director = m.Director,
            Writer = m.Writer,
            Country = m.Country,
            Awards = m.Awards,
            Metascore = m.Metascore,
            Rated = m.Rated,
            Price = m.Price,
            Stock = m.Stock,
            TrailerUrl = m.TrailerUrl,
            CategoryId = m.CategoryId,
            CategoryName = m.Category.Name,
            Actors = m.Actors.Select(a => new ActorDto 
            { 
                ActorId = a.ActorId, 
                Name = a.Name, 
                Bio = a.Bio, 
                ProfileImageUrl = a.ProfileImageUrl 
            }).ToList()
        };
    }

    public async Task<MovieDto> CreateAsync(MovieCreateDto createDto)
    {
        var movie = new Movie
        {
            Title = createDto.Title,
            Description = createDto.Description,
            ReleaseDate = createDto.ReleaseDate,
            Duration = createDto.Duration,
            Language = createDto.Language,
            PosterUrl = createDto.PosterUrl,
            ImdbId = createDto.ImdbId,
            ImdbRating = createDto.ImdbRating,
            ImdbVotes = createDto.ImdbVotes,
            Director = createDto.Director,
            Writer = createDto.Writer,
            Country = createDto.Country,
            Awards = createDto.Awards,
            Metascore = createDto.Metascore,
            Rated = createDto.Rated,
            Price = createDto.Price,
            Stock = createDto.Stock,
            TrailerUrl = createDto.TrailerUrl,
            CategoryId = createDto.CategoryId
        };

        _context.Movies.Add(movie);
        await _context.SaveChangesAsync();
        _cacheSignal.ResetMoviesCache();

        return await GetByIdAsync(movie.MovieId) ?? throw new Exception("Error retrieving created movie");
    }

    public async Task<MovieDto?> UpdateAsync(int id, MovieUpdateDto updateDto)
    {
        var movie = await _context.Movies.FindAsync(id);
        if (movie == null) return null;

        movie.Title = updateDto.Title;
        movie.Description = updateDto.Description;
        movie.ReleaseDate = updateDto.ReleaseDate;
        movie.Duration = updateDto.Duration;
        movie.Language = updateDto.Language;
        movie.PosterUrl = updateDto.PosterUrl;
        movie.ImdbId = updateDto.ImdbId;
        movie.ImdbRating = updateDto.ImdbRating;
        movie.ImdbVotes = updateDto.ImdbVotes;
        movie.Director = updateDto.Director;
        movie.Writer = updateDto.Writer;
        movie.Country = updateDto.Country;
        movie.Awards = updateDto.Awards;
        movie.Metascore = updateDto.Metascore;
        movie.Rated = updateDto.Rated;
        movie.Price = updateDto.Price;
        movie.Stock = updateDto.Stock;
        movie.TrailerUrl = updateDto.TrailerUrl;
        movie.CategoryId = updateDto.CategoryId;

        await _context.SaveChangesAsync();
        _cacheSignal.ResetMoviesCache();

        return await GetByIdAsync(movie.MovieId);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var movie = await _context.Movies.FindAsync(id);
        if (movie == null) return false;

        _context.Movies.Remove(movie);
        await _context.SaveChangesAsync();
        _cacheSignal.ResetMoviesCache();
        return true;
    }

    public async Task<IEnumerable<MovieDto>> GetRelatedAsync(int movieId)
    {
        var movie = await _context.Movies.FindAsync(movieId);
        if (movie == null) return Enumerable.Empty<MovieDto>();

        return await _context.Movies
            .Include(m => m.Category)
            .Where(m => m.CategoryId == movie.CategoryId && m.MovieId != movieId)
            .OrderByDescending(m => m.Rating)
            .Take(6)
            .Select(m => new MovieDto
            {
                MovieId = m.MovieId,
                Title = m.Title,
                Rating = m.Rating,
                PosterUrl = m.PosterUrl,
                Price = m.Price,
                CategoryName = m.Category.Name
            })
            .ToListAsync();
    }
}