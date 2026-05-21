using MovieManagementBackend.DTOs.Omdb;
using System.Threading.Tasks;

namespace MovieManagementBackend.Services
{
    public interface IOmdbService
    {
        Task<OmdbSearchResponseDto?> SearchMoviesAsync(string title);
        Task<OmdbMovieDetailDto?> GetMovieByImdbIdAsync(string imdbId);
        Task<OmdbMovieDetailDto?> GetMovieByTitleAsync(string title);
    }
}
