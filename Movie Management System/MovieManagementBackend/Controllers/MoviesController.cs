using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MovieManagementBackend.DTOs;
using MovieManagementBackend.Services;

namespace MovieManagementBackend.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MoviesController : ControllerBase
{
    private readonly IMovieService _movieService;

    public MoviesController(IMovieService movieService)
    {
        _movieService = movieService;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResponse<MovieDto>>> GetAllMovies([FromQuery] MovieQueryParameters parameters)
    {
        var movies = await _movieService.GetAllAsync(parameters);
        return Ok(movies);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<MovieDto>> GetMovie(int id)
    {
        var movie = await _movieService.GetByIdAsync(id);
        if (movie == null) return NotFound();

        return Ok(movie);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<MovieDto>> AddMovie(MovieCreateDto createDto)
    {
        var created = await _movieService.CreateAsync(createDto);
        return CreatedAtAction(nameof(GetMovie), new { id = created.MovieId }, created);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<MovieDto>> UpdateMovie(int id, MovieUpdateDto updateDto)
    {
        var updated = await _movieService.UpdateAsync(id, updateDto);
        if (updated == null) return NotFound();

        return Ok(updated);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteMovie(int id)
    {
        var success = await _movieService.DeleteAsync(id);
        if (!success) return NotFound();

        return NoContent();
    }

    [HttpGet("{id}/related")]
    public async Task<ActionResult<IEnumerable<MovieDto>>> GetRelatedMovies(int id)
    {
        var related = await _movieService.GetRelatedAsync(id);
        return Ok(related);
    }
}