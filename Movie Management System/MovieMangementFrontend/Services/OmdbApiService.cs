using MovieMangementFrontend.DTOs.Omdb;
using MovieMangementFrontend.Helpers;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace MovieMangementFrontend.Services
{
    public class OmdbApiService
    {
        private readonly HttpClient _httpClient;
        private readonly SessionHelper _sessionHelper;

        public OmdbApiService(HttpClient httpClient, SessionHelper sessionHelper)
        {
            _httpClient = httpClient;
            _sessionHelper = sessionHelper;
        }

        private void AddAuthHeader()
        {
            var token = _sessionHelper.GetToken();
            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
        }

        public async Task<List<OmdbSearchResultDto>> SearchMoviesAsync(string title)
        {
            AddAuthHeader();
            var response = await _httpClient.GetAsync($"api/omdb/search?title={Uri.EscapeDataString(title)}");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<List<OmdbSearchResultDto>>() ?? new List<OmdbSearchResultDto>();
            }
            return new List<OmdbSearchResultDto>();
        }

        public async Task<OmdbMovieDetailDto?> GetMovieDetailsAsync(string imdbId)
        {
            AddAuthHeader();
            var response = await _httpClient.GetAsync($"api/omdb/details/{imdbId}");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<OmdbMovieDetailDto>();
            }
            return null;
        }

        public async Task<bool> ImportMovieAsync(string imdbId, decimal price, int stock)
        {
            AddAuthHeader();
            var response = await _httpClient.PostAsJsonAsync("api/omdb/import", new { imdbId, price, stock });
            return response.IsSuccessStatusCode;
        }
    }
}
