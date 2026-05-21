using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MovieMangementFrontend.Models;
using MovieMangementFrontend.Services;

namespace MovieMangementFrontend.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly MovieApiService _movieService;
        private readonly CategoryApiService _categoryService;

        public HomeController(ILogger<HomeController> logger, MovieApiService movieService, CategoryApiService categoryService)
        {
            _logger = logger;
            _movieService = movieService;
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Index()
        {
            var moviesResponse = await _movieService.GetAllMoviesAsync("?pageSize=8&sortBy=rating"); // Fetch top movies
            var categories = await _categoryService.GetAllCategoriesAsync();

            ViewBag.FeaturedMovies = moviesResponse?.Data ?? new List<MovieDto>();
            ViewBag.Categories = categories ?? new List<CategoryDto>();

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult AccessDenied()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
