using System.Net.Http.Headers;
using System.Text.Json;
using MovieMangementFrontend.Helpers;

namespace MovieMangementFrontend.Services;

public abstract class BaseApiService
{
    protected readonly HttpClient _httpClient;
    protected readonly SessionHelper _sessionHelper;
    protected readonly JsonSerializerOptions _jsonOptions;

    public BaseApiService(HttpClient httpClient, SessionHelper sessionHelper)
    {
        _httpClient = httpClient;
        _sessionHelper = sessionHelper;
        _jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
    }

    protected void AddBearerToken()
    {
        var token = _sessionHelper.GetToken();
        if (!string.IsNullOrEmpty(token))
        {
            _httpClient.DefaultRequestHeaders.Authorization = null; 
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
    }
}