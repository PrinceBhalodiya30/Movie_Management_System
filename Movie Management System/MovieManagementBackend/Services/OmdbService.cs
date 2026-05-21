using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using MovieManagementBackend.DTOs.Omdb;
using MovieManagementBackend.Settings;
using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Serilog;

namespace MovieManagementBackend.Services
{
    public class OmdbService : IOmdbService
    {
        private readonly HttpClient _httpClient;
        private readonly OmdbSettings _settings;
        private readonly IMemoryCache _cache;
        private readonly JsonSerializerOptions _jsonOptions;

        public OmdbService(IHttpClientFactory httpClientFactory, IOptions<OmdbSettings> settings, IMemoryCache cache)
        {
            _httpClient = httpClientFactory.CreateClient();
            _settings = settings.Value;
            _cache = cache;
            _jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        }

        public async Task<OmdbSearchResponseDto?> SearchMoviesAsync(string title)
        {
            if (string.IsNullOrWhiteSpace(title)) return null;

            string cacheKey = $"omdb_search_{title.ToLower().Trim()}";
            if (_cache.TryGetValue(cacheKey, out OmdbSearchResponseDto? cachedResult))
            {
                Log.Information("OMDB Cache Hit for search: {Title}", title);
                return cachedResult;
            }

            try
            {
                string url = $"{_settings.BaseUrl}?s={Uri.EscapeDataString(title)}&apikey={_settings.ApiKey}";
                var response = await _httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                var content = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<OmdbSearchResponseDto>(content, _jsonOptions);

                if (result != null && result.Response == "True")
                {
                    _cache.Set(cacheKey, result, TimeSpan.FromMinutes(30));
                    return result;
                }
                
                Log.Warning("OMDB API Search Failed for {Title}: {Error}", title, result?.Error ?? "Unknown error");
                return result;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Exception in OMDB SearchMoviesAsync for {Title}", title);
                return null;
            }
        }

        public async Task<OmdbMovieDetailDto?> GetMovieByImdbIdAsync(string imdbId)
        {
            if (string.IsNullOrWhiteSpace(imdbId)) return null;

            string cacheKey = $"omdb_detail_{imdbId}";
            if (_cache.TryGetValue(cacheKey, out OmdbMovieDetailDto? cachedResult))
            {
                Log.Information("OMDB Cache Hit for detail: {ImdbId}", imdbId);
                return cachedResult;
            }

            try
            {
                string url = $"{_settings.BaseUrl}?i={imdbId}&plot=full&apikey={_settings.ApiKey}";
                var response = await _httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                var content = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<OmdbMovieDetailDto>(content, _jsonOptions);

                if (result != null && result.Response == "True")
                {
                    _cache.Set(cacheKey, result, TimeSpan.FromMinutes(60));
                    return result;
                }

                Log.Warning("OMDB API Detail Failed for {ImdbId}: {Error}", imdbId, result?.Error ?? "Unknown error");
                return null;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Exception in OMDB GetMovieByImdbIdAsync for {ImdbId}", imdbId);
                return null;
            }
        }

        public async Task<OmdbMovieDetailDto?> GetMovieByTitleAsync(string title)
        {
            if (string.IsNullOrWhiteSpace(title)) return null;

            try
            {
                string url = $"{_settings.BaseUrl}?t={Uri.EscapeDataString(title)}&plot=full&apikey={_settings.ApiKey}";
                var response = await _httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                var content = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<OmdbMovieDetailDto>(content, _jsonOptions);

                return (result != null && result.Response == "True") ? result : null;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Exception in OMDB GetMovieByTitleAsync for {Title}", title);
                return null;
            }
        }
    }
}
