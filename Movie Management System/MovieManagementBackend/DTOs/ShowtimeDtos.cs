using System;

namespace MovieManagementBackend.DTOs;

public class ShowtimeDto
{
    public int ShowtimeId { get; set; }
    public int MovieId { get; set; }
    public DateTime StartTime { get; set; }
    public string TheaterName { get; set; } = null!;
    public int AvailableSeats { get; set; }
}

public class SeatDto
{
    public int SeatId { get; set; }
    public int ShowtimeId { get; set; }
    public string SeatNumber { get; set; } = null!;
    public string Row { get; set; } = null!;
    public bool IsAvailable { get; set; }
}
