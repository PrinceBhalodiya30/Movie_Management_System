namespace MovieManagementBackend.DTOs;

public class DashboardDto
{
    public int TotalMovies { get; set; }
    public int TotalUsers { get; set; }
    public int TotalBookings { get; set; }
    public decimal TotalRevenue { get; set; }
    
    // Analytics
    public Dictionary<string, decimal> DailyRevenue { get; set; } = new();
    public Dictionary<string, int> StatusDistribution { get; set; } = new();
    public int TotalActors { get; set; }
    public int TotalCategories { get; set; }

    public List<TopMovieDto> TopMovies { get; set; } = new();
    public List<RecentBookingDto> RecentBookings { get; set; } = new();
    public List<LowStockMovieDto> LowStockMovies { get; set; } = new();
}

public class TopMovieDto
{
    public int MovieId { get; set; }
    public string Title { get; set; } = string.Empty;
    public int TotalBooked { get; set; }
}

public class RecentBookingDto
{
    public int BookingId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public DateTime BookingDate { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = string.Empty;
}

public class LowStockMovieDto
{
    public int MovieId { get; set; }
    public string Title { get; set; } = string.Empty;
    public int Stock { get; set; }
}
