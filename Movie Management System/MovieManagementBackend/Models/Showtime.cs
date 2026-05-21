using System;
using System.Collections.Generic;

namespace MovieManagementBackend.Models;

public class Showtime
{
    public int ShowtimeId { get; set; }
    public int MovieId { get; set; }
    public DateTime StartTime { get; set; }
    public string TheaterName { get; set; } = "Main Screen";
    public int AvailableSeats { get; set; }

    public virtual Movie Movie { get; set; } = null!;
    public virtual ICollection<Seat> Seats { get; set; } = new List<Seat>();
    public virtual ICollection<BookingItem> BookingItems { get; set; } = new List<BookingItem>();
}
