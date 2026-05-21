using System.Net.Http.Json;
using MovieMangementFrontend.Helpers;
using MovieMangementFrontend.Models;

namespace MovieMangementFrontend.Services;

public class UserApiService : BaseApiService
{
    public UserApiService(HttpClient httpClient, SessionHelper sessionHelper) : base(httpClient, sessionHelper) { }

    public async Task<UserProfileDto?> GetMyProfileAsync()
    {
        AddBearerToken();
        try {
            return await _httpClient.GetFromJsonAsync<UserProfileDto>("api/users/me", _jsonOptions);
        } catch { return null; }
    }

    public async Task<bool> UpdateProfileAsync(UpdateProfileDto dto)
    {
        AddBearerToken();
        var response = await _httpClient.PutAsJsonAsync("api/users/me", dto);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> ChangePasswordAsync(ChangePasswordDto dto)
    {
        AddBearerToken();
        var response = await _httpClient.PostAsJsonAsync("api/users/me/change-password", dto);
        return response.IsSuccessStatusCode;
    }
}
