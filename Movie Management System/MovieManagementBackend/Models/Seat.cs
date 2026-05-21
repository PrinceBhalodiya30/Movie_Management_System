using System;

namespace MovieManagementBackend.Models;

public class Seat
{
    public int SeatId { get; set; }
    public int ShowtimeId { get; set; }
    public string SeatNumber { get; set; } = null!; // e.g., A1, B5
    public string Row { get; set; } = null!;
    public bool IsAvailable { get; set; } = true;

    public virtual Showtime Showtime { get; set; } = null!;
}
