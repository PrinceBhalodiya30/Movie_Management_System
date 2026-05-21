using MovieManagementBackend.DTOs;

namespace MovieManagementBackend.Services;

public interface IActorService
{
    Task<IEnumerable<ActorDto>> GetAllAsync();
    Task<ActorDto?> GetByIdAsync(int id);
    Task<ActorDto> CreateAsync(ActorCreateDto createDto);
    Task<ActorDto?> UpdateAsync(int id, ActorCreateDto updateDto);
    Task<bool> DeleteAsync(int id);
    Task<IEnumerable<MovieDto>> GetMoviesByActorAsync(int actorId);
}