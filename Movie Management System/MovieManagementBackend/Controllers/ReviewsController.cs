using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MovieManagementBackend.DTOs;
using MovieManagementBackend.Services;

namespace MovieManagementBackend.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ReviewsController : ControllerBase
{
    private readonly IReviewService _reviewService;

    public ReviewsController(IReviewService reviewService)
    {
        _reviewService = reviewService;
    }

    [HttpPost]
    [Authorize(Roles = "Customer")]
    public async Task<ActionResult<ReviewDto>> AddReview(ReviewCreateDto createDto)
    {
        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out int userId))
            return Unauthorized();

        try
        {
            var review = await _reviewService.AddReviewAsync(userId, createDto);
            return StatusCode(201, review);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("movie/{id}")]
    public async Task<ActionResult<IEnumerable<ReviewDto>>> GetMovieReviews(int id)
    {
        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        int? userId = int.TryParse(userIdString, out int parsedId) ? parsedId : null;
        
        var reviews = await _reviewService.GetByMovieAsync(id, userId);
        return Ok(reviews);
    }

    [HttpPost("{id}/like")]
    [Authorize]
    public async Task<IActionResult> ToggleLike(int id)
    {
        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out int userId))
            return Unauthorized();

        await _reviewService.ToggleLikeAsync(id, userId);
        return Ok();
    }

    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> DeleteReview(int id)
    {
        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out int userId))
            return Unauthorized();

        var userRole = User.FindFirstValue(ClaimTypes.Role) ?? "";

        var success = await _reviewService.DeleteReviewAsync(id, userId, userRole);
        if (!success) return BadRequest(new { message = "Unable to delete review or permission denied." });

        return NoContent();
    }
}