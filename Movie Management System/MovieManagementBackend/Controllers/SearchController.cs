using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieManagementBackend.Models;

namespace MovieManagementBackend.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SearchController : ControllerBase
{
    private readonly MovieManagementDbContext _context;

    public SearchController(MovieManagementDbContext context)
    {
        _context = context;
    }

    [HttpGet("autocomplete")]
    public async Task<IActionResult> Autocomplete(string term)
    {
        if (string.IsNullOrWhiteSpace(term) || term.Length < 2)
            return Ok(new { movies = new List<object>(), actors = new List<object>(), categories = new List<object>() });

        var lowerTerm = term.ToLower();

        var movies = await _context.Movies
            .Where(m => m.Title.ToLower().Contains(lowerTerm))
            .Take(5)
            .Select(m => new { m.MovieId, m.Title, m.PosterUrl })
            .ToListAsync();

        var actors = await _context.Actors
            .Where(a => a.Name.ToLower().Contains(lowerTerm))
            .Take(3)
            .Select(a => new { a.ActorId, a.Name, Image = a.ProfileImageUrl })
            .ToListAsync();

        var categories = await _context.Categories
            .Where(c => c.Name.ToLower().Contains(lowerTerm))
            .Take(3)
            .Select(c => new { c.CategoryId, c.Name })
            .ToListAsync();

        return Ok(new { movies, actors, categories });
    }
}
