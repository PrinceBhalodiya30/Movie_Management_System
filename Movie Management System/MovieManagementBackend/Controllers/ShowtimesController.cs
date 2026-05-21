using Microsoft.AspNetCore.Mvc;
using MovieManagementBackend.DTOs;
using MovieManagementBackend.Services;

namespace MovieManagementBackend.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ShowtimesController : ControllerBase
{
    private readonly IShowtimeService _showtimeService;

    public ShowtimesController(IShowtimeService showtimeService)
    {
        _showtimeService = showtimeService;
    }

    [HttpGet("movie/{movieId}")]
    public async Task<ActionResult<IEnumerable<ShowtimeDto>>> GetByMovie(int movieId)
    {
        var showtimes = await _showtimeService.GetByMovieAsync(movieId);
        return Ok(showtimes.Select(s => new ShowtimeDto
        {
            ShowtimeId = s.ShowtimeId,
            MovieId = s.MovieId,
            StartTime = s.StartTime,
            TheaterName = s.TheaterName,
            AvailableSeats = s.AvailableSeats
        }));
    }

    [HttpGet("{id}/seats")]
    public async Task<ActionResult<IEnumerable<SeatDto>>> GetSeats(int id)
    {
        var seats = await _showtimeService.GetSeatsAsync(id);
        return Ok(seats.Select(s => new SeatDto
        {
            SeatId = s.SeatId,
            ShowtimeId = s.ShowtimeId,
            SeatNumber = s.SeatNumber,
            Row = s.Row,
            IsAvailable = s.IsAvailable
        }));
    }
}
