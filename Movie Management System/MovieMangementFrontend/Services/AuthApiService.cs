using System.Net.Http.Json;
using MovieMangementFrontend.Helpers;
using MovieMangementFrontend.Models;

namespace MovieMangementFrontend.Services;

public class AuthApiService : BaseApiService
{
    public AuthApiService(HttpClient httpClient, SessionHelper sessionHelper) : base(httpClient, sessionHelper) { }

    public async Task<AuthResponseDto?> RegisterAsync(RegisterDto dto)
    {
        var response = await _httpClient.PostAsJsonAsync("api/auth/register", dto);
        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadFromJsonAsync<AuthResponseDto>(_jsonOptions);
        }
        return null;
    }

    public async Task<AuthResponseDto?> LoginAsync(LoginDto dto)
    {
        var response = await _httpClient.PostAsJsonAsync("api/auth/login", dto);
        if (response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadFromJsonAsync<AuthResponseDto>(_jsonOptions);
            if (result != null)
            {
                _sessionHelper.SaveToken(result.Token);
                _sessionHelper.SaveUserId(result.User.UserId);
                _sessionHelper.SaveUserRole(result.User.Role);
                _sessionHelper.SaveFullName(result.User.FullName);
            }
            return result;
        }
        return null;
    }
}