using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MovieManagementBackend.DTOs;
using MovieManagementBackend.Services;

namespace MovieManagementBackend.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ActorsController : ControllerBase
{
    private readonly IActorService _actorService;

    public ActorsController(IActorService actorService)
    {
        _actorService = actorService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ActorDto>>> GetAll()
    {
        var actors = await _actorService.GetAllAsync();
        return Ok(actors);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ActorDto>> GetById(int id)
    {
        var actor = await _actorService.GetByIdAsync(id);
        if (actor == null) return NotFound();

        return Ok(actor);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<ActorDto>> Create(ActorCreateDto createDto)
    {
        var created = await _actorService.CreateAsync(createDto);
        return CreatedAtAction(nameof(GetById), new { id = created.ActorId }, created);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<ActorDto>> Update(int id, ActorCreateDto updateDto)
    {
        var updated = await _actorService.UpdateAsync(id, updateDto);
        if (updated == null) return NotFound();

        return Ok(updated);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await _actorService.DeleteAsync(id);
        if (!success) return NotFound();

        return NoContent();
    }

    [HttpGet("{id}/movies")]
    public async Task<ActionResult<IEnumerable<MovieDto>>> GetMovies(int id)
    {
        var movies = await _actorService.GetMoviesByActorAsync(id);
        return Ok(movies);
    }
}