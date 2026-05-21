namespace MovieManagementBackend.DTOs;

public class RevenueStatDto
{
    public DateTime Date { get; set; }
    public decimal Revenue { get; set; }
    public int BookingCount { get; set; }
}

public class PromoCodeDto
{
    public int PromoCodeId { get; set; }
    public string Code { get; set; } = null!;
    public int DiscountPercentage { get; set; }
    public DateTime ExpiryDate { get; set; }
    public int? UsageLimit { get; set; }
    public int CurrentUsage { get; set; }
    public bool IsActive { get; set; }
}

public class PromoCodeCreateDto
{
    public string Code { get; set; } = null!;
    public int DiscountPercentage { get; set; }
    public DateTime ExpiryDate { get; set; }
    public int? UsageLimit { get; set; }
}
