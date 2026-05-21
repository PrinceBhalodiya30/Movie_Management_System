namespace MovieManagementBackend.DTOs;

public class BookingDto
{
    public int BookingId { get; set; }
    public DateTime BookingDate { get; set; }
    public decimal TotalAmount { get; set; }
    public string PaymentStatus { get; set; } = null!;
    public int UserId { get; set; }
    
    public List<BookingItemDto> Items { get; set; } = new List<BookingItemDto>();
    public string? PromoCode { get; set; }
}

public class BookingItemDto
{
    public int BookingItemId { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public int MovieId { get; set; }
    public string? MovieTitle { get; set; }
    public int? ShowtimeId { get; set; }
    public string? SeatNumber { get; set; }
}

public class BookingCreateDto
{
    public List<BookingItemCreateDto> Items { get; set; } = new List<BookingItemCreateDto>();
    public string? PromoCode { get; set; }
}

public class BookingItemCreateDto
{
    public int MovieId { get; set; }
    public int Quantity { get; set; }
    public int? ShowtimeId { get; set; }
    public string? SeatNumber { get; set; }
}
