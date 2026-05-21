using Microsoft.AspNetCore.Mvc;
using MovieMangementFrontend.Helpers;
using MovieMangementFrontend.Services;
using MovieMangementFrontend.DTOs.Omdb;
using MovieMangementFrontend.Filters;
using System.Threading.Tasks;

namespace MovieMangementFrontend.Controllers
{
    [RoleAuthorize("Admin", "Manager")]
    public class OmdbController : Controller
    {
        private readonly OmdbApiService _omdbApiService;

        public OmdbController(OmdbApiService omdbApiService)
        {
            _omdbApiService = omdbApiService;
        }

        [HttpGet]
        public IActionResult Search()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Search(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                ModelState.AddModelError("", "Please enter a movie title.");
                return View();
            }

            var results = await _omdbApiService.SearchMoviesAsync(title);
            ViewBag.Results = results;
            ViewBag.SearchTitle = title;
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Preview(string id)
        {
            if (string.IsNullOrEmpty(id)) return RedirectToAction("Search");

            var detail = await _omdbApiService.GetMovieDetailsAsync(id);
            if (detail == null)
            {
                TempData["Error"] = "Could not fetch movie details from OMDB.";
                return RedirectToAction("Search");
            }

            return View(detail);
        }

        [HttpPost]
        public async Task<IActionResult> Import(string imdbId, decimal price, int stock)
        {
            if (price <= 0)
            {
                TempData["Error"] = "Price must be greater than zero.";
                return RedirectToAction("Preview", new { id = imdbId });
            }

            var success = await _omdbApiService.ImportMovieAsync(imdbId, price, stock);
            if (success)
            {
                TempData["Success"] = "Movie imported successfully into the system!";
                return RedirectToAction("Index", "Movies");
            }
            else
            {
                TempData["Error"] = "Failed to import movie. It might already exist or there was a server error.";
                return RedirectToAction("Preview", new { id = imdbId });
            }
        }

        // AJAX proxy endpoints for the _OmdbSearchWidget
        [HttpGet("/api/client/omdb/search")]
        public async Task<IActionResult> ApiSearch(string title)
        {
            var results = await _omdbApiService.SearchMoviesAsync(title);
            return Json(results);
        }

        [HttpGet("/api/client/omdb/details/{id}")]
        public async Task<IActionResult> ApiDetails(string id)
        {
            var detail = await _omdbApiService.GetMovieDetailsAsync(id);
            return Json(detail);
        }
    }
}
