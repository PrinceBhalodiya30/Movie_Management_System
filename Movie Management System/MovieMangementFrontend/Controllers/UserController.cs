using Microsoft.AspNetCore.Mvc;
using MovieMangementFrontend.Models;
using MovieMangementFrontend.Services;

namespace MovieMangementFrontend.Controllers;

public class UserController : Controller
{
    private readonly UserApiService _userApiService;

    public UserController(UserApiService userApiService)
    {
        _userApiService = userApiService;
    }

    public async Task<IActionResult> Profile()
    {
        var profile = await _userApiService.GetMyProfileAsync();
        if (profile == null) return RedirectToAction("Login", "Auth");
        return View(profile);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateProfile(UpdateProfileDto dto)
    {
        var success = await _userApiService.UpdateProfileAsync(dto);
        if (success) TempData["SuccessMessage"] = "Profile updated successfully!";
        else TempData["ErrorMessage"] = "Failed to update profile.";
        
        return RedirectToAction(nameof(Profile));
    }

    [HttpPost]
    public async Task<IActionResult> ChangePassword(ChangePasswordDto dto)
    {
        var success = await _userApiService.ChangePasswordAsync(dto);
        if (success) TempData["SuccessMessage"] = "Password changed successfully!";
        else TempData["ErrorMessage"] = "Failed to change password. Check your current password.";
        
        return RedirectToAction(nameof(Profile));
    }
}
