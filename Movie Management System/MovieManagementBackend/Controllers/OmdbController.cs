using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MovieManagementBackend.DTOs.Omdb;
using MovieManagementBackend.Models;
using MovieManagementBackend.Services;
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace MovieManagementBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,Manager")]
    public class OmdbController : ControllerBase
    {
        private readonly IOmdbService _omdbService;
        private readonly MovieManagementDbContext _context;

        public OmdbController(IOmdbService omdbService, MovieManagementDbContext context)
        {
            _omdbService = omdbService;
            _context = context;
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                return BadRequest(new { Message = "Title is required" });

            var result = await _omdbService.SearchMoviesAsync(title);
            if (result == null || result.Response == "False")
                return NotFound(new { Message = result?.Error ?? "No movies found for that title" });

            return Ok(result.Search);
        }

        [HttpGet("details/{imdbId}")]
        public async Task<IActionResult> GetDetails(string imdbId)
        {
            if (string.IsNullOrWhiteSpace(imdbId))
                return BadRequest(new { Message = "IMDB ID is required" });

            var result = await _omdbService.GetMovieByImdbIdAsync(imdbId);
            if (result == null)
                return NotFound(new { Message = "Movie not found" });

            return Ok(result);
        }

        [HttpPost("import")]
        public async Task<IActionResult> Import([FromBody] ImportRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.ImdbId))
                return BadRequest(new { Message = "IMDB ID is required" });

            var detail = await _omdbService.GetMovieByImdbIdAsync(request.ImdbId);
            if (detail == null)
                return NotFound(new { Message = "Movie details not found from OMDB" });

            // Check if already exists
            var existing = await _context.Movies.AnyAsync(m => m.Title.ToLower() == detail.Title.ToLower());
            if (existing)
                return Conflict(new { Message = $"Movie '{detail.Title}' already exists in the system." });

            // Parse Duration
            int duration = 0;
            if (!string.IsNullOrEmpty(detail.Runtime) && detail.Runtime != "N/A")
            {
                var match = System.Text.RegularExpressions.Regex.Match(detail.Runtime, @"\d+");
                if (match.Success) int.TryParse(match.Value, out duration);
            }

            // Parse Rating
            double rating = 0;
            if (!string.IsNullOrEmpty(detail.imdbRating) && detail.imdbRating != "N/A")
            {
                double.TryParse(detail.imdbRating, out rating);
            }

            // Parse ReleaseDate
            DateOnly releaseDate = DateOnly.FromDateTime(DateTime.Now);
            if (!string.IsNullOrEmpty(detail.Released) && detail.Released != "N/A")
            {
                if (DateTime.TryParse(detail.Released, out var parsedDate))
                {
                    releaseDate = DateOnly.FromDateTime(parsedDate);
                }
            }

            // Category Matching
            var categories = await _context.Categories.ToListAsync();
            int categoryId = 1; // Default
            if (!string.IsNullOrEmpty(detail.Genre) && detail.Genre != "N/A")
            {
                var firstGenre = detail.Genre.Split(',').First().Trim();
                var matchedCategory = categories.FirstOrDefault(c => c.Name.Contains(firstGenre, StringComparison.OrdinalIgnoreCase));
                
                if (matchedCategory != null) 
                {
                    categoryId = matchedCategory.CategoryId;
                }
                else 
                {
                    // Create new category if it doesn't exist
                    var newCategory = new Category { Name = firstGenre };
                    await _context.Categories.AddAsync(newCategory);
                    await _context.SaveChangesAsync();
                    categoryId = newCategory.CategoryId;
                }
            }

            var movie = new Movie
            {
                Title = detail.Title,
                Description = detail.Plot ?? "No description available",
                Language = !string.IsNullOrEmpty(detail.Language) && detail.Language != "N/A" ? detail.Language : "English",
                Duration = duration,
                Rating = (decimal)rating, 
                ReleaseDate = releaseDate,
                PosterUrl = detail.Poster != "N/A" ? detail.Poster : string.Empty,
                ImdbId = detail.imdbID,
                ImdbRating = (decimal)rating,
                ImdbVotes = detail.imdbVotes,
                Director = detail.Director != "N/A" ? detail.Director : null,
                Writer = detail.Writer != "N/A" ? detail.Writer : null,
                Country = detail.Country != "N/A" ? detail.Country : null,
                Awards = detail.Awards != "N/A" ? detail.Awards : null,
                Metascore = detail.Metascore != "N/A" ? detail.Metascore : null,
                Rated = detail.Rated != "N/A" ? detail.Rated : null,
                Price = request.Price,
                Stock = request.Stock,
                CategoryId = categoryId
            };

            await _context.Movies.AddAsync(movie);
            await _context.SaveChangesAsync();

            // Handle Actors
            if (!string.IsNullOrEmpty(detail.Actors) && detail.Actors != "N/A")
            {
                var actorNames = detail.Actors.Split(',').Select(a => a.Trim());
                foreach (var actorName in actorNames)
                {
                    var actor = await _context.Actors.FirstOrDefaultAsync(a => a.Name.ToLower() == actorName.ToLower());
                    if (actor == null)
                    {
                        actor = new Actor { Name = actorName, Bio = "Imported from OMDB" };
                        await _context.Actors.AddAsync(actor);
                        await _context.SaveChangesAsync();
                    }

                    movie.Actors.Add(actor);
                }
                await _context.SaveChangesAsync();
            }

            return CreatedAtAction("GetDetails", new { imdbId = request.ImdbId }, movie);
        }
    }

    public class ImportRequest
    {
        public string ImdbId { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }
    }
}
