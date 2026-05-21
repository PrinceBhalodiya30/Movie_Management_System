using Microsoft.AspNetCore.Mvc;
using MovieMangementFrontend.Models;
using MovieMangementFrontend.Services;

namespace MovieMangementFrontend.Controllers
{
    public class AuthController : Controller
    {
        private readonly AuthApiService _authService;
        private readonly Helpers.SessionHelper _sessionHelper;

        public AuthController(AuthApiService authService, Helpers.SessionHelper sessionHelper)
        {
            _authService = authService;
            _sessionHelper = sessionHelper;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginDto loginDto)
        {
            if (!ModelState.IsValid)
                return View(loginDto);

            var result = await _authService.LoginAsync(loginDto);

            if (result != null)
            {
                TempData["SuccessMessage"] = "Successfully logged in.";
                return RedirectToAction("Index", "Movies");
            }

            ModelState.AddModelError(string.Empty, "Invalid login attempt.");
            return View(loginDto);
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterDto registerDto)
        {
            if (!ModelState.IsValid)
                return View(registerDto);

            var result = await _authService.RegisterAsync(registerDto);

            if (result != null)
            {
                TempData["SuccessMessage"] = "Registration successful. Please login.";
                return RedirectToAction("Login");
            }

            ModelState.AddModelError(string.Empty, "Registration failed. Email might be taken.");
            return View(registerDto);
        }

        [HttpPost]
        public IActionResult Logout()
        {
            _sessionHelper.ClearSession();
            TempData["SuccessMessage"] = "You have been logged out.";
            return RedirectToAction("Index", "Movies");
        }
    }
}
