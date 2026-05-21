using System.Net.Http.Json;
using MovieMangementFrontend.Helpers;
using MovieMangementFrontend.Models;

namespace MovieMangementFrontend.Services;

public class MovieApiService : BaseApiService
{
    public MovieApiService(HttpClient httpClient, SessionHelper sessionHelper) : base(httpClient, sessionHelper) { }

    public async Task<PagedResponse<MovieDto>?> GetAllMoviesAsync(string queryString = "")
    {
        AddBearerToken();
        var response = await _httpClient.GetAsync($"api/movies{queryString}");
        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadFromJsonAsync<PagedResponse<MovieDto>>(_jsonOptions);
        }
        return null;
    }

    public async Task<MovieDto?> GetMovieByIdAsync(int id)
    {
        AddBearerToken();
        var response = await _httpClient.GetAsync($"api/movies/{id}");
        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadFromJsonAsync<MovieDto>(_jsonOptions);
        }
        return null;
    }

    public async Task<MovieDto?> CreateMovieAsync(MovieCreateDto dto)
    {
        AddBearerToken();
        var response = await _httpClient.PostAsJsonAsync("api/movies", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<MovieDto>(_jsonOptions);
    }

    public async Task<MovieDto?> UpdateMovieAsync(int id, MovieUpdateDto dto)
    {
        AddBearerToken();
        var response = await _httpClient.PutAsJsonAsync($"api/movies/{id}", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<MovieDto>(_jsonOptions);
    }

    public async Task<bool> DeleteMovieAsync(int id)
    {
        AddBearerToken();
        var response = await _httpClient.DeleteAsync($"api/movies/{id}");
        return response.IsSuccessStatusCode;
    }

    public async Task<IEnumerable<MovieDto>?> GetRelatedMoviesAsync(int movieId)
    {
        return await _httpClient.GetFromJsonAsync<IEnumerable<MovieDto>>($"api/movies/{movieId}/related", _jsonOptions);
    }
}