using System.Net.Http.Json;
using MovieMangementFrontend.Helpers;
using MovieMangementFrontend.Models;

namespace MovieMangementFrontend.Services;

public class WatchlistApiService : BaseApiService
{
    public WatchlistApiService(HttpClient httpClient, SessionHelper sessionHelper) : base(httpClient, sessionHelper) { }

    public async Task<List<WatchlistDto>> GetWatchlistAsync()
    {
        AddBearerToken();
        return await _httpClient.GetFromJsonAsync<List<WatchlistDto>>("api/watchlist", _jsonOptions) ?? new List<WatchlistDto>();
    }

    public async Task<bool> AddToWatchlistAsync(int movieId)
    {
        AddBearerToken();
        var response = await _httpClient.PostAsync($"api/watchlist/{movieId}", null);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> RemoveFromWatchlistAsync(int movieId)
    {
        AddBearerToken();
        var response = await _httpClient.DeleteAsync($"api/watchlist/{movieId}");
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> IsInWatchlistAsync(int movieId)
    {
        AddBearerToken();
        return await _httpClient.GetFromJsonAsync<bool>($"api/watchlist/check/{movieId}", _jsonOptions);
    }
}
