using System.Net.Http.Json;
using MovieMangementFrontend.Helpers;
using MovieMangementFrontend.Models;

namespace MovieMangementFrontend.Services;

public class ActorApiService : BaseApiService
{
    public ActorApiService(HttpClient httpClient, SessionHelper sessionHelper) : base(httpClient, sessionHelper) { }

    public async Task<List<ActorDto>> GetAllActorsAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<ActorDto>>("api/actors", _jsonOptions) ?? new List<ActorDto>();
    }

    public async Task<ActorDto?> GetActorByIdAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<ActorDto>($"api/actors/{id}", _jsonOptions);
    }

    public async Task<ActorDto?> CreateActorAsync(ActorDto dto)
    {
        AddBearerToken();
        var response = await _httpClient.PostAsJsonAsync("api/actors", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<ActorDto>(_jsonOptions);
    }

    public async Task<ActorDto?> UpdateActorAsync(int id, ActorDto dto)
    {
        AddBearerToken();
        var response = await _httpClient.PutAsJsonAsync($"api/actors/{id}", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<ActorDto>(_jsonOptions);
    }

    public async Task<bool> DeleteActorAsync(int id)
    {
        AddBearerToken();
        var response = await _httpClient.DeleteAsync($"api/actors/{id}");
        return response.IsSuccessStatusCode;
    }

    public async Task<List<MovieDto>> GetActorMoviesAsync(int actorId)
    {
        return await _httpClient.GetFromJsonAsync<List<MovieDto>>($"api/actors/{actorId}/movies", _jsonOptions) ?? new List<MovieDto>();
    }
}