using System;
using System.Collections.Generic;

namespace MovieManagementBackend.Models;

public partial class BookingItem
{
    public int BookingItemId { get; set; }

    public int Quantity { get; set; }

    public decimal Price { get; set; }

    public int BookingId { get; set; }

    public int MovieId { get; set; }

    public virtual Booking Booking { get; set; } = null!;

    public virtual Movie Movie { get; set; } = null!;

    public int? ShowtimeId { get; set; }
    public virtual Showtime? Showtime { get; set; }
    public string? SeatNumber { get; set; }
}
