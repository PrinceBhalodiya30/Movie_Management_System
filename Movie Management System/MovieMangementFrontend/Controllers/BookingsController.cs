using Microsoft.AspNetCore.Mvc;
using MovieMangementFrontend.Models;
using MovieMangementFrontend.Services;
using MovieMangementFrontend.Filters;

namespace MovieMangementFrontend.Controllers
{
    public class BookingsController : Controller
    {
        private readonly BookingApiService _bookingService;
        private readonly MovieApiService _movieService;
        private readonly ShowtimeApiService _showtimeService;

        public BookingsController(BookingApiService bookingService, MovieApiService movieService, ShowtimeApiService showtimeService)
        {
            _bookingService  = bookingService;
            _movieService    = movieService;
            _showtimeService = showtimeService;
        }

        [RoleAuthorize("Admin", "Manager", "Staff")]
        public async Task<IActionResult> Index(string? statusFilter, string? customerSearch, int pageNumber = 1)
        {
            var qs = $"?pageNumber={pageNumber}&pageSize=15";
            if (!string.IsNullOrEmpty(statusFilter) && statusFilter != "All")
                qs += "&status=" + statusFilter;

            var paged = await _bookingService.GetAllBookingsAsync(qs);
            ViewBag.StatusFilter    = statusFilter ?? "All";
            ViewBag.CustomerSearch  = customerSearch ?? "";
            return View(paged ?? new PagedResponse<BookingDto>());
        }

        [RoleAuthorize("Customer")]
        public async Task<IActionResult> MyBookings()
        {
            var paged = await _bookingService.GetMyBookingsAsync();
            return View(paged?.Data ?? new List<BookingDto>());
        }

        // GET: Bookings/Book/{movieId}
        [RoleAuthorize]
        public async Task<IActionResult> Book(int movieId)
        {
            var movie = await _movieService.GetMovieByIdAsync(movieId);
            if (movie == null) return NotFound();
            
            var showtimes = await _showtimeService.GetShowtimesByMovieAsync(movieId) ?? new List<ShowtimeDto>();
            
            ViewBag.Movie = movie;
            ViewBag.Showtimes = showtimes;
            return View();
        }

        [HttpGet]
        public async Task<JsonResult> GetSeats(int showtimeId)
        {
            var seats = await _showtimeService.GetSeatsByShowtimeAsync(showtimeId);
            return Json(seats);
        }

        [HttpPost]
        [RoleAuthorize("Customer")]
        public async Task<IActionResult> Create(BookingCreateDto dto)
        {
            if (dto.Items.Count > 0 && dto.Items[0].Quantity > 0)
            {
                var result = await _bookingService.CreateBookingAsync(dto);
                if (result != null)
                {
                    TempData["SuccessMessage"] = "Booking created successfully!";
                    return RedirectToAction("MyBookings");
                }
            }
            TempData["ErrorMessage"] = "Failed to create booking.";
            return RedirectToAction("Index", "Movies");
        }

        [HttpPost]
        [RoleAuthorize("Admin", "Manager", "Staff")]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var result = await _bookingService.UpdateBookingStatusAsync(id, status);
            TempData[result != null ? "SuccessMessage" : "ErrorMessage"] =
                result != null ? "Booking status updated." : "Failed to update status.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [RoleAuthorize("Customer")]
        public async Task<IActionResult> Cancel(int id)
        {
            var success = await _bookingService.CancelBookingAsync(id);
            if (success) TempData["SuccessMessage"] = "Booking cancelled successfully!";
            else TempData["ErrorMessage"] = "Failed to cancel booking.";

            return RedirectToAction(nameof(MyBookings));
        }

        [RoleAuthorize("Customer")]
        public async Task<IActionResult> DownloadInvoice(int id)
        {
            var pdf = await _bookingService.GetInvoicePdfAsync(id);
            if (pdf == null) return NotFound();
            return File(pdf, "application/pdf", $"Invoice_{id}.pdf");
        }
    }
}
