using System.Net.Http.Json;
using MovieMangementFrontend.Helpers;
using MovieMangementFrontend.Models;

namespace MovieMangementFrontend.Services;

public class ShowtimeApiService : BaseApiService
{
    public ShowtimeApiService(HttpClient httpClient, SessionHelper sessionHelper) : base(httpClient, sessionHelper) { }

    public async Task<List<ShowtimeDto>> GetShowtimesByMovieAsync(int movieId)
    {
        return await _httpClient.GetFromJsonAsync<List<ShowtimeDto>>($"api/showtimes/movie/{movieId}", _jsonOptions) ?? new List<ShowtimeDto>();
    }

    public async Task<List<SeatDto>> GetSeatsByShowtimeAsync(int showtimeId)
    {
        return await _httpClient.GetFromJsonAsync<List<SeatDto>>($"api/showtimes/{showtimeId}/seats", _jsonOptions) ?? new List<SeatDto>();
    }
}
