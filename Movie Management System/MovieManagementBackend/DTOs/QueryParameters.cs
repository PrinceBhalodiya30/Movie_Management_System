namespace MovieManagementBackend.DTOs;

public class PagedResponse<T>
{
    public IEnumerable<T> Data { get; set; } = Enumerable.Empty<T>();
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
}

public class MovieQueryParameters
{
    // Filtering
    public string? Search { get; set; }
    public string? Title { get; set; }
    public int? CategoryId { get; set; }
    public string? Language { get; set; }
    public decimal? MinRating { get; set; }
    public decimal? MaxRating { get; set; }
    public int? ActorId { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }

    // Sorting
    public string? SortBy { get; set; }       // e.g., title, releaseDate, rating
    public string? SortOrder { get; set; }    // asc (default) or desc

    // Pagination
    private int _pageNumber = 1;
    public int PageNumber 
    { 
        get => _pageNumber; 
        set => _pageNumber = value < 1 ? 1 : value; 
    }

    private int _pageSize = 10;
    public int PageSize 
    { 
        get => _pageSize; 
        set => _pageSize = value > 10000 ? 10000 : (value < 1 ? 10 : value); 
    }
}

public class BookingQueryParameters
{
    // Filtering
    public string? Status { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }

    // Pagination
    private int _pageNumber = 1;
    public int PageNumber 
    { 
        get => _pageNumber; 
        set => _pageNumber = value < 1 ? 1 : value; 
    }

    private int _pageSize = 10;
    public int PageSize 
    { 
        get => _pageSize; 
        set => _pageSize = value > 10000 ? 10000 : (value < 1 ? 10 : value); 
    }
}