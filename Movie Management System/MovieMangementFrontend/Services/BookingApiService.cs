using System.Net.Http.Json;
using MovieMangementFrontend.Helpers;
using MovieMangementFrontend.Models;

namespace MovieMangementFrontend.Services;

public class BookingApiService : BaseApiService
{
    public BookingApiService(HttpClient httpClient, SessionHelper sessionHelper) : base(httpClient, sessionHelper) { }

    public async Task<BookingDto?> CreateBookingAsync(BookingCreateDto dto)
    {
        AddBearerToken();
        var response = await _httpClient.PostAsJsonAsync("api/bookings", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<BookingDto>(_jsonOptions);
    }

    public async Task<bool> CancelBookingAsync(int id)
    {
        AddBearerToken();
        var response = await _httpClient.DeleteAsync($"api/bookings/{id}/cancel");
        return response.IsSuccessStatusCode;
    }

    public async Task<byte[]?> GetInvoicePdfAsync(int id)
    {
        AddBearerToken();
        var response = await _httpClient.GetAsync($"api/bookings/{id}/invoice");
        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadAsByteArrayAsync();
    }

    public async Task<PagedResponse<BookingDto>?> GetMyBookingsAsync(string queryString = "")
    {
        AddBearerToken();
        var response = await _httpClient.GetAsync($"api/bookings/my{queryString}");
        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadFromJsonAsync<PagedResponse<BookingDto>>(_jsonOptions);
        }
        return null;
    }

    public async Task<PagedResponse<BookingDto>?> GetAllBookingsAsync(string queryString = "")
    {
        AddBearerToken();
        return await _httpClient.GetFromJsonAsync<PagedResponse<BookingDto>>($"api/bookings{queryString}", _jsonOptions);
    }

    public async Task<BookingDto?> UpdateBookingStatusAsync(int id, string status)
    {
        AddBearerToken();
        var response = await _httpClient.PutAsJsonAsync($"api/bookings/{id}/status", status);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<BookingDto>(_jsonOptions);
    }
}