using MovieManagementBackend.DTOs;

namespace MovieManagementBackend.Services;

public interface ICategoryService
{
    Task<IEnumerable<CategoryDto>> GetAllAsync();
    Task<CategoryDto?> GetByIdAsync(int id);
    Task<CategoryDto> CreateAsync(CategoryCreateDto createDto);
    Task<CategoryDto?> UpdateAsync(int id, CategoryCreateDto updateDto);
    Task<bool> DeleteAsync(int id);
}