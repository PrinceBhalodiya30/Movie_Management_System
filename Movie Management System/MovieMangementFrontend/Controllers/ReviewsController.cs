using Microsoft.AspNetCore.Mvc;
using MovieMangementFrontend.Models;
using MovieMangementFrontend.Services;
using MovieMangementFrontend.Filters;

namespace MovieMangementFrontend.Controllers
{
    [RoleAuthorize("Customer")]
    public class ReviewsController : Controller
    {
        private readonly ReviewApiService _reviewService;

        public ReviewsController(ReviewApiService reviewService)
        {
            _reviewService = reviewService;
        }

        [HttpPost]
        public async Task<IActionResult> Create(ReviewCreateDto dto)
        {
            var result = await _reviewService.AddReviewAsync(dto);
            if (result != null)
            {
                TempData["SuccessMessage"] = "Review submitted successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to submit review. You can only review once.";
            }
            return RedirectToAction("Details", "Movies", new { id = dto.MovieId });
        }
    }
}
