using MovieManagementBackend.DTOs;

namespace MovieManagementBackend.Services;

public interface IMovieService
{
    Task<PagedResponse<MovieDto>> GetAllAsync(MovieQueryParameters queryParams);
    Task<MovieDto?> GetByIdAsync(int id);
    Task<MovieDto> CreateAsync(MovieCreateDto createDto);
    Task<MovieDto?> UpdateAsync(int id, MovieUpdateDto updateDto);
    Task<bool> DeleteAsync(int id);
    Task<IEnumerable<MovieDto>> GetRelatedAsync(int movieId);
}