using System;

namespace MovieManagementBackend.Models;

public class PromoCode
{
    public int PromoCodeId { get; set; }
    public string Code { get; set; } = null!;
    public decimal DiscountPercentage { get; set; }
    public DateTime ExpiryDate { get; set; }
    public bool IsActive { get; set; } = true;
    public int? UsageLimit { get; set; }
    public int CurrentUsage { get; set; }
}
