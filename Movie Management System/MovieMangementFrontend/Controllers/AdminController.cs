using System.Text;
using Microsoft.AspNetCore.Mvc;
using MovieMangementFrontend.Filters;
using MovieMangementFrontend.Services;

namespace MovieMangementFrontend.Controllers;

[RoleAuthorize("Admin")]
public class AdminController : Controller
{
    private readonly DashboardApiService _dashboardService;
    private readonly MovieApiService _movieService;
    private readonly BookingApiService _bookingService;
    private readonly AdminApiService _adminService;

    public AdminController(DashboardApiService dashboardService, MovieApiService movieService, BookingApiService bookingService, AdminApiService adminService)
    {
        _dashboardService = dashboardService;
        _movieService = movieService;
        _bookingService = bookingService;
        _adminService = adminService;
    }

    public async Task<IActionResult> Dashboard()
    {
        var stats = await _dashboardService.GetStatsAsync();
        ViewBag.RevenueStats = await _adminService.GetRevenueStatsAsync(7);
        return View(stats);
    }

    public async Task<IActionResult> ExportMovies()
    {
        var pagedResult = await _movieService.GetAllMoviesAsync("?pageNumber=1&pageSize=10000");
        var movies = pagedResult?.Data ?? Array.Empty<Models.MovieDto>();

        var builder = new StringBuilder();
        builder.AppendLine("MovieId,Title,ReleaseDate,Price,Stock,CategoryName");

        foreach (var m in movies)
        {
            var title = (m.Title ?? "").Replace('"', '\'');
            var category = (m.CategoryName ?? "").Replace('"', '\'');
            builder.AppendLine(m.MovieId + "," + title + "," + m.ReleaseDate + "," + m.Price + "," + m.Stock + "," + category);
        }

        return File(Encoding.UTF8.GetBytes(builder.ToString()), "text/csv", "movies.csv");
    }

    public async Task<IActionResult> ExportBookings()
    {
        var pagedResult = await _bookingService.GetAllBookingsAsync("?pageNumber=1&pageSize=10000");
        var bookings = pagedResult?.Data ?? Array.Empty<Models.BookingDto>();

        var builder = new StringBuilder();
        builder.AppendLine("BookingId,BookingDate,TotalAmount,PaymentStatus,UserId");

        foreach (var b in bookings)
        {
            var status = (b.PaymentStatus ?? "").Replace('"', '\'');
            builder.AppendLine(b.BookingId + "," + b.BookingDate + "," + b.TotalAmount + "," + status + "," + b.UserId);
        }

        return File(Encoding.UTF8.GetBytes(builder.ToString()), "text/csv", "bookings.csv");
    }

    public async Task<IActionResult> PromoCodes()
    {
        var promos = await _adminService.GetAllPromoCodesAsync();
        return View(promos ?? new List<Models.PromoCodeDto>());
    }

    [HttpPost]
    public async Task<IActionResult> CreatePromoCode(Models.PromoCodeCreateDto dto)
    {
        // Simple implementation for demo
        await _adminService.CreatePromoCodeAsync(dto);
        return RedirectToAction(nameof(PromoCodes));
    }

    [HttpPost]
    public async Task<IActionResult> DeletePromoCode(int id)
    {
        await _adminService.DeletePromoCodeAsync(id);
        return RedirectToAction(nameof(PromoCodes));
    }

    public async Task<IActionResult> Users()
    {
        var users = await _adminService.GetAllUsersAsync();
        return View(users ?? new List<Models.UserDto>());
    }

    [HttpPost]
    public async Task<IActionResult> ChangeUserRole(int userId, string role)
    {
        await _adminService.UpdateUserRoleAsync(userId, role);
        return RedirectToAction(nameof(Users));
    }
}
