using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MovieManagementBackend.Services;
using System.Security.Claims;

namespace MovieManagementBackend.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class WatchlistController : ControllerBase
{
    private readonly IWatchlistService _watchlistService;

    public WatchlistController(IWatchlistService watchlistService)
    {
        _watchlistService = watchlistService;
    }

    private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var list = await _watchlistService.GetUserWatchlistAsync(GetUserId());
        return Ok(list);
    }

    [HttpPost("{movieId}")]
    public async Task<IActionResult> Add(int movieId)
    {
        var success = await _watchlistService.AddToWatchlistAsync(GetUserId(), movieId);
        if (!success) return BadRequest("Failed to add to watchlist");
        return Ok(new { message = "Added to watchlist" });
    }

    [HttpDelete("{movieId}")]
    public async Task<IActionResult> Remove(int movieId)
    {
        var success = await _watchlistService.RemoveFromWatchlistAsync(GetUserId(), movieId);
        if (!success) return NotFound();
        return Ok(new { message = "Removed from watchlist" });
    }

    [HttpGet("check/{movieId}")]
    public async Task<IActionResult> Check(int movieId)
    {
        var isIn = await _watchlistService.IsInWatchlistAsync(GetUserId(), movieId);
        return Ok(isIn);
    }
}
