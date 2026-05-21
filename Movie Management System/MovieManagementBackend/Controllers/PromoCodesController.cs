using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MovieManagementBackend.DTOs;
using MovieManagementBackend.Services;

namespace MovieManagementBackend.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Admin")]
public class PromoCodesController : ControllerBase
{
    private readonly IPromoCodeService _promoService;

    public PromoCodesController(IPromoCodeService promoService)
    {
        _promoService = promoService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PromoCodeDto>>> GetAll()
    {
        return Ok(await _promoService.GetAllAsync());
    }

    [HttpPost]
    public async Task<ActionResult<PromoCodeDto>> Create(PromoCodeCreateDto dto)
    {
        var result = await _promoService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetAll), new { }, result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await _promoService.DeleteAsync(id);
        if (!success) return NotFound();
        return NoContent();
    }

    [HttpPost("{id}/toggle")]
    public async Task<IActionResult> Toggle(int id)
    {
        var success = await _promoService.ToggleStatusAsync(id);
        if (!success) return NotFound();
        return Ok();
    }
}
