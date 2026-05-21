using Microsoft.AspNetCore.Mvc;
using MovieMangementFrontend.Models;
using MovieMangementFrontend.Services;
using MovieMangementFrontend.Filters;

namespace MovieMangementFrontend.Controllers
{
    public class CategoriesController : Controller
    {
        private readonly CategoryApiService _categoryService;

        public CategoriesController(CategoryApiService categoryService)
        {
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Index()
        {
            var list = await _categoryService.GetAllCategoriesAsync() ?? new List<CategoryDto>();
            // Wrap in PagedResponse for consistent view model
            var paged = new PagedResponse<CategoryDto>
            {
                Data        = list,
                TotalCount  = list.Count,
                PageNumber  = 1,
                PageSize    = 1000,
                TotalPages  = 1
            };
            return View(paged);
        }

        [RoleAuthorize("Admin", "Manager")]
        [HttpPost]
        public async Task<IActionResult> Create(CategoryDto dto)
        {
            if (ModelState.IsValid)
            {
                await _categoryService.CreateCategoryAsync(dto);
                TempData["SuccessMessage"] = "Category created.";
            }
            return RedirectToAction("Index");
        }

        [RoleAuthorize("Admin", "Manager")]
        [HttpPost]
        public async Task<IActionResult> Edit(int id, CategoryDto dto)
        {
            if (ModelState.IsValid)
            {
                await _categoryService.UpdateCategoryAsync(id, dto);
                TempData["SuccessMessage"] = "Category updated.";
            }
            return RedirectToAction("Index");
        }

        [RoleAuthorize("Admin", "Manager")]
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _categoryService.DeleteCategoryAsync(id);
            TempData["SuccessMessage"] = "Category deleted.";
            return RedirectToAction("Index");
        }
    }
}
