using System.Net.Http.Json;
using MovieMangementFrontend.Helpers;
using MovieMangementFrontend.Models;

namespace MovieMangementFrontend.Services;

public class ReviewApiService : BaseApiService
{
    public ReviewApiService(HttpClient httpClient, SessionHelper sessionHelper) : base(httpClient, sessionHelper) { }

    public async Task<ReviewDto?> AddReviewAsync(ReviewCreateDto dto)
    {
        AddBearerToken();
        var response = await _httpClient.PostAsJsonAsync("api/reviews", dto);
        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadFromJsonAsync<ReviewDto>(_jsonOptions);
        }
        return null;
    }

    public async Task<IEnumerable<ReviewDto>?> GetMovieReviewsAsync(int movieId)
    {
        AddBearerToken(); // Optional, but send it if we have it
        return await _httpClient.GetFromJsonAsync<IEnumerable<ReviewDto>>($"api/reviews/movie/{movieId}", _jsonOptions);
    }

    public async Task<bool> ToggleLikeAsync(int id)
    {
        AddBearerToken();
        var response = await _httpClient.PostAsync($"api/reviews/{id}/like", null);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteReviewAsync(int id)
    {
        AddBearerToken();
        var response = await _httpClient.DeleteAsync($"api/reviews/{id}");
        return response.IsSuccessStatusCode;
    }
}