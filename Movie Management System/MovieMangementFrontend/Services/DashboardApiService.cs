using System.Net.Http.Json;
using MovieMangementFrontend.Helpers;
using MovieMangementFrontend.Models;

namespace MovieMangementFrontend.Services;

public class DashboardApiService : BaseApiService
{
    public DashboardApiService(HttpClient httpClient, SessionHelper sessionHelper) : base(httpClient, sessionHelper) { }

    public async Task<DashboardDto?> GetStatsAsync()
    {
        AddBearerToken();
        return await _httpClient.GetFromJsonAsync<DashboardDto>("api/dashboard", _jsonOptions);
    }
}
