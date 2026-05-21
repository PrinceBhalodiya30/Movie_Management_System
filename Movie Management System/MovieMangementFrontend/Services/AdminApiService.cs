using System.Net.Http.Json;
using MovieMangementFrontend.Helpers;
using MovieMangementFrontend.Models;

namespace MovieMangementFrontend.Services;

public class AdminApiService : BaseApiService
{
    public AdminApiService(HttpClient httpClient, SessionHelper sessionHelper) : base(httpClient, sessionHelper) { }

    public async Task<IEnumerable<RevenueStatDto>?> GetRevenueStatsAsync(int days = 7)
    {
        AddBearerToken();
        var response = await _httpClient.GetAsync($"api/bookings/revenue-stats?days={days}");
        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadFromJsonAsync<IEnumerable<RevenueStatDto>>(_jsonOptions);
        }
        return null;
    }

    // Placeholder for Promo Code management
    public async Task<IEnumerable<PromoCodeDto>?> GetAllPromoCodesAsync()
    {
        AddBearerToken();
        return await _httpClient.GetFromJsonAsync<IEnumerable<PromoCodeDto>>("api/promocodes", _jsonOptions);
    }

    public async Task<bool> CreatePromoCodeAsync(PromoCodeCreateDto dto)
    {
        AddBearerToken();
        var response = await _httpClient.PostAsJsonAsync("api/promocodes", dto);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeletePromoCodeAsync(int id)
    {
        AddBearerToken();
        var response = await _httpClient.DeleteAsync($"api/promocodes/{id}");
        return response.IsSuccessStatusCode;
    }

    public async Task<IEnumerable<UserDto>?> GetAllUsersAsync()
    {
        AddBearerToken();
        return await _httpClient.GetFromJsonAsync<IEnumerable<UserDto>>("api/users", _jsonOptions);
    }

    public async Task<bool> UpdateUserRoleAsync(int userId, string role)
    {
        AddBearerToken();
        var response = await _httpClient.PostAsJsonAsync($"api/users/{userId}/role", role);
        return response.IsSuccessStatusCode;
    }
}
