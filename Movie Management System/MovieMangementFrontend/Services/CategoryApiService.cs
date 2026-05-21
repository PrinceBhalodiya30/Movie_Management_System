using System.Net.Http.Json;
using MovieMangementFrontend.Helpers;
using MovieMangementFrontend.Models;

namespace MovieMangementFrontend.Services;

public class CategoryApiService : BaseApiService
{
    public CategoryApiService(HttpClient httpClient, SessionHelper sessionHelper) : base(httpClient, sessionHelper) { }

    public async Task<List<CategoryDto>> GetAllCategoriesAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<CategoryDto>>("api/categories", _jsonOptions) ?? new List<CategoryDto>();
    }

    public async Task<CategoryDto?> GetCategoryByIdAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<CategoryDto>($"api/categories/{id}", _jsonOptions);
    }

    public async Task<CategoryDto?> CreateCategoryAsync(CategoryDto dto)
    {
        AddBearerToken();
        var response = await _httpClient.PostAsJsonAsync("api/categories", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<CategoryDto>(_jsonOptions);
    }

    public async Task<CategoryDto?> UpdateCategoryAsync(int id, CategoryDto dto)
    {
        AddBearerToken();
        var response = await _httpClient.PutAsJsonAsync($"api/categories/{id}", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<CategoryDto>(_jsonOptions);
    }

    public async Task<bool> DeleteCategoryAsync(int id)
    {
        AddBearerToken();
        var response = await _httpClient.DeleteAsync($"api/categories/{id}");
        return response.IsSuccessStatusCode;
    }
}