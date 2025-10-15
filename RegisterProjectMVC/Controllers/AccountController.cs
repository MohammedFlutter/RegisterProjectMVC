using auth_test.Data.Services;
using auth_test.Dtos;
using FistMvc.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace RegisterProjectMVC.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAuthenticationService _authService;

        public AccountController(IAuthenticationService authService)
        {
            _authService = authService;
        }

        // ----------------- REGISTER -----------------
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterRequest model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _authService.Register(model);

            if (!result.IsSuccess)
            {
                ViewBag.Error = result.ErrorMessage;
                return View(model);
            }

            // Save JWT in session (optional)
            HttpContext.Session.SetString("AccessToken", result.Data.AccessToken);
            HttpContext.Session.SetString("UserEmail", result.Data.Email);

            return RedirectToAction("Index", "Home");
        }

        // ----------------- LOGIN -----------------
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginRequest model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _authService.Login(model);

            if (!result.IsSuccess)
            {
                ViewBag.Error = result.ErrorMessage;
                return View(model);
            }

            HttpContext.Session.SetString("AccessToken", result.Data.AccessToken);
            HttpContext.Session.SetString("UserEmail", result.Data.Email);

            return RedirectToAction("Index", "Home");
        }

        // ----------------- LOGOUT -----------------
        [HttpPost]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        // ----------------- REFRESH TOKEN (optional) -----------------
        [HttpPost]
        public async Task<IActionResult> Refresh(string refreshToken)
        {
            var result = await _authService.GetToken(refreshToken);

            if (!result.IsSuccess)
                return Unauthorized(result.ErrorMessage);

            HttpContext.Session.SetString("AccessToken", result.Data.AccessToken);
            return Ok(result.Data);
        }
    }
}
