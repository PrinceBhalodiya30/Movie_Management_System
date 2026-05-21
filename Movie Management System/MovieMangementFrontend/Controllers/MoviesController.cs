using Microsoft.AspNetCore.Mvc;
using MovieMangementFrontend.Models;
using MovieMangementFrontend.Services;
using MovieMangementFrontend.Filters;

namespace MovieMangementFrontend.Controllers
{
    public class MoviesController : Controller
    {
        private readonly MovieApiService _movieService;
        private readonly CategoryApiService _categoryService;
        private readonly WatchlistApiService _watchlistService;
        private readonly ReviewApiService _reviewService;

        public MoviesController(MovieApiService movieService, CategoryApiService categoryService, WatchlistApiService watchlistService, ReviewApiService reviewService)
        {
            _movieService = movieService;
            _categoryService = categoryService;
            _watchlistService = watchlistService;
            _reviewService = reviewService;
        }

        public async Task<IActionResult> Watchlist()
        {
            var list = await _watchlistService.GetWatchlistAsync();
            return View(list);
        }

        [HttpPost]
        public async Task<IActionResult> ToggleWatchlist(int movieId)
        {
            var isIn = await _watchlistService.IsInWatchlistAsync(movieId);
            if (isIn)
                await _watchlistService.RemoveFromWatchlistAsync(movieId);
            else
                await _watchlistService.AddToWatchlistAsync(movieId);

            return Json(new { success = true, isIn = !isIn });
        }

        public async Task<IActionResult> Index(string search, int? categoryId, string sortBy, decimal? minRating, decimal? minPrice, decimal? maxPrice, int pageNumber = 1, int pageSize = 12)
        {
            var queryString = "?pageNumber=" + pageNumber + "&pageSize=" + pageSize;
            if (!string.IsNullOrEmpty(search)) queryString += "&search=" + search;
            if (categoryId.HasValue) queryString += "&categoryId=" + categoryId.Value;
            if (!string.IsNullOrEmpty(sortBy)) queryString += "&sortBy=" + sortBy;
            if (minRating.HasValue) queryString += "&minRating=" + minRating.Value;
            if (minPrice.HasValue) queryString += "&minPrice=" + minPrice.Value;
            if (maxPrice.HasValue) queryString += "&maxPrice=" + maxPrice.Value;

            var pagedResult = await _movieService.GetAllMoviesAsync(queryString);
            ViewBag.Categories = await _categoryService.GetAllCategoriesAsync();

            ViewBag.SearchTerm = search;
            ViewBag.CurrentCategory = categoryId;
            ViewBag.SortBy = sortBy;
            ViewBag.MinRating = minRating;
            ViewBag.MinPrice = minPrice;
            ViewBag.MaxPrice = maxPrice;

            return View(pagedResult ?? new PagedResponse<MovieDto>());
        }

        public async Task<IActionResult> Details(int id)
        {
            var movie = await _movieService.GetMovieByIdAsync(id);
            if (movie == null)
            {
                return NotFound();
            }
            return View(movie);
        }

        [RoleAuthorize("Admin", "Manager")]
        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = await _categoryService.GetAllCategoriesAsync();
            return View();
        }

        [HttpPost]
        [RoleAuthorize("Admin", "Manager")]
        public async Task<IActionResult> Create(MovieCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = await _categoryService.GetAllCategoriesAsync();
                return View(dto);
            }
            
            await _movieService.CreateMovieAsync(dto);
            TempData["SuccessMessage"] = "Movie created successfully.";
            return RedirectToAction("Index");
        }

        [RoleAuthorize("Admin", "Manager")]
        public async Task<IActionResult> Edit(int id)
        {
            var movie = await _movieService.GetMovieByIdAsync(id);
            if (movie == null) return NotFound();

            ViewBag.Categories = await _categoryService.GetAllCategoriesAsync();
            var dto = new MovieUpdateDto
            {
                Title = movie.Title,
                Description = movie.Description,
                ReleaseDate = movie.ReleaseDate,
                Duration = movie.Duration,
                Language = movie.Language,
                PosterUrl = movie.PosterUrl,
                Price = movie.Price,
                Stock = movie.Stock,
                CategoryId = movie.CategoryId
            };
            return View(dto);
        }

        [HttpPost]
        [RoleAuthorize("Admin", "Manager")]
        public async Task<IActionResult> Edit(int id, MovieUpdateDto dto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = await _categoryService.GetAllCategoriesAsync();
                return View(dto);
            }

            await _movieService.UpdateMovieAsync(id, dto);
            TempData["SuccessMessage"] = "Movie updated successfully.";
            return RedirectToAction("Details", new { id });
        }

        [RoleAuthorize("Admin", "Manager")]
        public async Task<IActionResult> Delete(int id)
        {
            var movie = await _movieService.GetMovieByIdAsync(id);
            if (movie == null) return NotFound();
            return View(movie);
        }

        [HttpPost, ActionName("Delete")]
        [RoleAuthorize("Admin", "Manager")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _movieService.DeleteMovieAsync(id);
            TempData["SuccessMessage"] = "Movie deleted successfully.";
            return RedirectToAction("Index");
        }
        [HttpPost]
        public async Task<IActionResult> ToggleReviewLike(int reviewId)
        {
            var success = await _reviewService.ToggleLikeAsync(reviewId);
            return Json(new { success });
        }
    }
}
