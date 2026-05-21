using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using MovieManagementBackend.DTOs;
using MovieManagementBackend.Models;
using MovieManagementBackend.Helpers;

namespace MovieManagementBackend.Services;

public class CategoryService : ICategoryService
{
    private readonly MovieManagementDbContext _context;
    private readonly IMemoryCache _cache;
    private readonly CacheSignal _cacheSignal;

    public CategoryService(MovieManagementDbContext context, IMemoryCache cache, CacheSignal cacheSignal)
    {
        _context = context;
        _cache = cache;
        _cacheSignal = cacheSignal;
    }

    public async Task<IEnumerable<CategoryDto>> GetAllAsync()
    {
        const string cacheKey = "Categories_All";
        if (_cache.TryGetValue(cacheKey, out IEnumerable<CategoryDto>? cachedResult) && cachedResult != null)
        {
            return cachedResult;
        }

        var categories = await _context.Categories
            .Select(c => new CategoryDto
            {
                CategoryId = c.CategoryId,
                Name = c.Name,
                Description = c.Description
            }).ToListAsync();

        var cacheOptions = new MemoryCacheEntryOptions()
            .SetAbsoluteExpiration(TimeSpan.FromMinutes(5))
            .AddExpirationToken(_cacheSignal.GetCategoriesChangeToken());
        
        _cache.Set(cacheKey, categories, cacheOptions);

        return categories;
    }

    public async Task<CategoryDto?> GetByIdAsync(int id)
    {
        var c = await _context.Categories.FindAsync(id);
        if (c == null) return null;

        return new CategoryDto
        {
            CategoryId = c.CategoryId,
            Name = c.Name,
            Description = c.Description
        };
    }

    public async Task<CategoryDto> CreateAsync(CategoryCreateDto createDto)
    {
        var category = new Category
        {
            Name = createDto.Name,
            Description = createDto.Description
        };

        _context.Categories.Add(category);
        await _context.SaveChangesAsync();
        _cacheSignal.ResetCategoriesCache();

        return new CategoryDto
        {
            CategoryId = category.CategoryId,
            Name = category.Name,
            Description = category.Description
        };
    }

    public async Task<CategoryDto?> UpdateAsync(int id, CategoryCreateDto updateDto)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category == null) return null;

        category.Name = updateDto.Name;
        category.Description = updateDto.Description;
        await _context.SaveChangesAsync();
        _cacheSignal.ResetCategoriesCache();

        return new CategoryDto
        {
            CategoryId = category.CategoryId,
            Name = category.Name,
            Description = category.Description
        };
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category == null) return false;

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();
        _cacheSignal.ResetCategoriesCache();
        return true;
    }
}