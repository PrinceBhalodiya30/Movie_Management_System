using Microsoft.EntityFrameworkCore;
using MovieManagementBackend.DTOs;
using MovieManagementBackend.Models;

namespace MovieManagementBackend.Services;

public class ActorService : IActorService
{
    private readonly MovieManagementDbContext _context;

    public ActorService(MovieManagementDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ActorDto>> GetAllAsync()
    {
        return await _context.Actors
            .Select(a => new ActorDto
            {
                ActorId = a.ActorId,
                Name = a.Name,
                Bio = a.Bio,
                ProfileImageUrl = a.ProfileImageUrl
            }).ToListAsync();
    }

    public async Task<ActorDto?> GetByIdAsync(int id)
    {
        var a = await _context.Actors.FindAsync(id);
        if (a == null) return null;

        return new ActorDto
        {
            ActorId = a.ActorId,
            Name = a.Name,
            Bio = a.Bio,
            ProfileImageUrl = a.ProfileImageUrl
        };
    }

    public async Task<ActorDto> CreateAsync(ActorCreateDto createDto)
    {
        var actor = new Actor
        {
            Name = createDto.Name,
            Bio = createDto.Bio,
            ProfileImageUrl = createDto.ProfileImageUrl
        };

        _context.Actors.Add(actor);
        await _context.SaveChangesAsync();

        return new ActorDto
        {
            ActorId = actor.ActorId,
            Name = actor.Name,
            Bio = actor.Bio,
            ProfileImageUrl = actor.ProfileImageUrl
        };
    }

    public async Task<ActorDto?> UpdateAsync(int id, ActorCreateDto updateDto)
    {
        var actor = await _context.Actors.FindAsync(id);
        if (actor == null) return null;

        actor.Name = updateDto.Name;
        actor.Bio = updateDto.Bio;
        actor.ProfileImageUrl = updateDto.ProfileImageUrl;
        await _context.SaveChangesAsync();

        return new ActorDto
        {
            ActorId = actor.ActorId,
            Name = actor.Name,
            Bio = actor.Bio,
            ProfileImageUrl = actor.ProfileImageUrl
        };
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var actor = await _context.Actors.FindAsync(id);
        if (actor == null) return false;

        _context.Actors.Remove(actor);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<MovieDto>> GetMoviesByActorAsync(int actorId)
    {
        return await _context.Movies
            .Include(m => m.Category)
            .Where(m => m.Actors.Any(a => a.ActorId == actorId))
            .OrderByDescending(m => m.ReleaseDate)
            .Select(m => new MovieDto
            {
                MovieId = m.MovieId,
                Title = m.Title,
                ReleaseDate = m.ReleaseDate,
                Rating = m.Rating,
                PosterUrl = m.PosterUrl,
                Price = m.Price,
                CategoryName = m.Category.Name
            })
            .ToListAsync();
    }
}