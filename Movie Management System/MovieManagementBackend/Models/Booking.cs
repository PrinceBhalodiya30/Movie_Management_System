using System;
using System.Collections.Generic;

namespace MovieManagementBackend.Models;

public partial class Booking
{
    public int BookingId { get; set; }

    public DateTime BookingDate { get; set; }

    public decimal TotalAmount { get; set; }

    public string PaymentStatus { get; set; } = null!;

    public int UserId { get; set; }

    public virtual ICollection<BookingItem> BookingItems { get; set; } = new List<BookingItem>();

    public virtual User User { get; set; } = null!;

    public int? PromoCodeId { get; set; }
    public virtual PromoCode? PromoCode { get; set; }
}
