using Microsoft.AspNetCore.Mvc;
using MovieMangementFrontend.Models;
using MovieMangementFrontend.Services;
using MovieMangementFrontend.Filters;

namespace MovieMangementFrontend.Controllers
{
    public class ActorsController : Controller
    {
        private readonly ActorApiService _actorService;

        public ActorsController(ActorApiService actorService)
        {
            _actorService = actorService;
        }

        public async Task<IActionResult> Index()
        {
            var list = await _actorService.GetAllActorsAsync() ?? new List<ActorDto>();
            var paged = new PagedResponse<ActorDto>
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
        public async Task<IActionResult> Create(ActorDto dto)
        {
            if (ModelState.IsValid)
            {
                await _actorService.CreateActorAsync(dto);
                TempData["SuccessMessage"] = "Actor created.";
            }
            return RedirectToAction("Index");
        }

        [RoleAuthorize("Admin", "Manager")]
        [HttpPost]
        public async Task<IActionResult> Edit(int id, ActorDto dto)
        {
            if (ModelState.IsValid)
            {
                await _actorService.UpdateActorAsync(id, dto);
                TempData["SuccessMessage"] = "Actor updated.";
            }
            return RedirectToAction("Index");
        }

        [RoleAuthorize("Admin", "Manager")]
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _actorService.DeleteActorAsync(id);
            TempData["SuccessMessage"] = "Actor deleted.";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Details(int id)
        {
            var actor = await _actorService.GetActorByIdAsync(id);
            if (actor == null) return NotFound();

            var movies = await _actorService.GetActorMoviesAsync(id);
            ViewBag.Movies = movies;
            return View(actor);
        }
    }
}
