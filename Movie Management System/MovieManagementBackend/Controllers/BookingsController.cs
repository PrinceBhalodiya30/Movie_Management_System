using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MovieManagementBackend.DTOs;
using MovieManagementBackend.Services;

namespace MovieManagementBackend.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize] // All booking actions require auth
public class BookingsController : ControllerBase
{
    private readonly IBookingService _bookingService;
    private readonly IInvoiceService _invoiceService;

    public BookingsController(IBookingService bookingService, IInvoiceService invoiceService)
    {
        _bookingService = bookingService;
        _invoiceService = invoiceService;
    }

    [HttpGet("{id}/invoice")]
    public async Task<IActionResult> DownloadInvoice(int id)
    {
        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out int userId))
            return Unauthorized();

        var bookings = await _bookingService.GetMyBookingsAsync(userId, new BookingQueryParameters());
        var booking = bookings.Data.FirstOrDefault(b => b.BookingId == id);
        if (booking == null) return NotFound();

        var pdf = _invoiceService.GenerateInvoicePdf(booking);
        return File(pdf, "application/pdf", $"Invoice_{id}.pdf");
    }

    [HttpPost]
    [Authorize(Roles = "Customer")]
    public async Task<ActionResult<BookingDto>> CreateBooking(BookingCreateDto createDto)
    {
        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out int userId))
            return Unauthorized();

        try
        {
            var booking = await _bookingService.CreateBookingAsync(userId, createDto);
            return StatusCode(201, booking);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("my")]
    [Authorize(Roles = "Customer")]
    public async Task<ActionResult<PagedResponse<BookingDto>>> GetMyBookings([FromQuery] BookingQueryParameters parameters)
    {
        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out int userId))
            return Unauthorized();

        var bookings = await _bookingService.GetMyBookingsAsync(userId, parameters);
        return Ok(bookings);
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Staff")]
    public async Task<ActionResult<PagedResponse<BookingDto>>> GetAllBookings([FromQuery] BookingQueryParameters parameters)
    {
        var bookings = await _bookingService.GetAllBookingsAsync(parameters);
        return Ok(bookings);
    }

    [HttpPut("{id}/status")]
    [Authorize(Roles = "Admin,Staff")]
    public async Task<ActionResult<BookingDto>> UpdateStatus(int id, [FromBody] string status)
    {
        var updated = await _bookingService.UpdateStatusAsync(id, status);
        if (updated == null) return NotFound();

        return Ok(updated);
    }

    [HttpDelete("{id}/cancel")]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> Cancel(int id)
    {
        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out int userId))
            return Unauthorized();

        var success = await _bookingService.CancelBookingAsync(id, userId);
        if (!success) return BadRequest(new { message = "Cannot cancel booking. It may not exist, belong to you, or is already processed." });

        return NoContent();
    }

    [HttpGet("revenue-stats")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<IEnumerable<RevenueStatDto>>> GetRevenueStats([FromQuery] int days = 7)
    {
        var stats = await _bookingService.GetRevenueStatsAsync(days);
        return Ok(stats);
    }
}
