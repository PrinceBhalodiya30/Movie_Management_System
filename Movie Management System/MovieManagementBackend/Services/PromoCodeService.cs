using Microsoft.EntityFrameworkCore;
using MovieManagementBackend.DTOs;
using MovieManagementBackend.Models;

namespace MovieManagementBackend.Services;

public interface IPromoCodeService
{
    Task<IEnumerable<PromoCodeDto>> GetAllAsync();
    Task<PromoCodeDto> CreateAsync(PromoCodeCreateDto dto);
    Task<bool> DeleteAsync(int id);
    Task<bool> ToggleStatusAsync(int id);
}

public class PromoCodeService : IPromoCodeService
{
    private readonly MovieManagementDbContext _context;

    public PromoCodeService(MovieManagementDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<PromoCodeDto>> GetAllAsync()
    {
        return await _context.PromoCodes
            .Select(p => new PromoCodeDto
            {
                PromoCodeId = p.PromoCodeId,
                Code = p.Code,
                DiscountPercentage = (int)p.DiscountPercentage,
                ExpiryDate = p.ExpiryDate,
                UsageLimit = p.UsageLimit,
                CurrentUsage = p.CurrentUsage,
                IsActive = p.IsActive
            })
            .OrderByDescending(p => p.PromoCodeId)
            .ToListAsync();
    }

    public async Task<PromoCodeDto> CreateAsync(PromoCodeCreateDto dto)
    {
        var promo = new PromoCode
        {
            Code = dto.Code.ToUpper(),
            DiscountPercentage = dto.DiscountPercentage,
            ExpiryDate = dto.ExpiryDate,
            UsageLimit = dto.UsageLimit,
            CurrentUsage = 0,
            IsActive = true
        };

        _context.PromoCodes.Add(promo);
        await _context.SaveChangesAsync();

        return new PromoCodeDto
        {
            PromoCodeId = promo.PromoCodeId,
            Code = promo.Code,
            DiscountPercentage = (int)promo.DiscountPercentage,
            ExpiryDate = promo.ExpiryDate,
            UsageLimit = promo.UsageLimit,
            CurrentUsage = promo.CurrentUsage,
            IsActive = promo.IsActive
        };
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var promo = await _context.PromoCodes.FindAsync(id);
        if (promo == null) return false;

        _context.PromoCodes.Remove(promo);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ToggleStatusAsync(int id)
    {
        var promo = await _context.PromoCodes.FindAsync(id);
        if (promo == null) return false;

        promo.IsActive = !promo.IsActive;
        await _context.SaveChangesAsync();
        return true;
    }
}
