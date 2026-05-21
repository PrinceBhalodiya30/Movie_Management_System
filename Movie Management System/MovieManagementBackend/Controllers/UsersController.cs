using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieManagementBackend.Models;

namespace MovieManagementBackend.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Admin")]
public class UsersController : ControllerBase
{
    private readonly MovieManagementDbContext _context;

    public UsersController(MovieManagementDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<object>>> GetAll()
    {
        var users = await _context.Users
            .Select(u => new {
                u.UserId,
                u.FullName,
                u.Email,
                u.Role,
                u.CreatedAt
            })
            .ToListAsync();
        return Ok(users);
    }

    [HttpPost("{id}/role")]
    public async Task<IActionResult> ChangeRole(int id, [FromBody] string newRole)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null) return NotFound();

        var validRoles = new[] { "Admin", "Manager", "Staff", "Customer" };
        if (!validRoles.Contains(newRole)) return BadRequest("Invalid role");

        user.Role = newRole;
        await _context.SaveChangesAsync();
        return Ok();
    }
}