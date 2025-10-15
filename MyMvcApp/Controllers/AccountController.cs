using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyMvcApp.Models.ViewModels;
using MyMvcApp.Services;

namespace MyMvcApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAuthService _authService;
        private readonly ICartService _cartService;
        private readonly IUserService _userService;

        public AccountController(IAuthService authService, ICartService cartService, IUserService userService)
        {
            _authService = authService;
            _cartService = cartService;
            _userService = userService;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (_authService.IsAuthenticated(HttpContext))
            {
                return RedirectToAction("Index", "Home");
            }

            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var success = await _authService.LoginAsync(HttpContext, model.Email, model.Password, model.RememberMe);
            if (!success)
            {
                ModelState.AddModelError(string.Empty, "Invalid email or password.");
                return View(model);
            }

            // Merge session cart with user cart if user was logged in
            var sessionId = HttpContext.Session.Id;
            var user = await _authService.GetCurrentUserAsync(HttpContext);
            if (user != null)
            {
                await _cartService.MergeCartsAsync(sessionId, user.Id);
            }

            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            {
                return Redirect(model.ReturnUrl);
            }

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Register()
        {
            if (_authService.IsAuthenticated(HttpContext))
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var success = await _authService.RegisterAsync(model.Email, model.Password, model.FirstName, model.LastName, model.PhoneNumber, model.Gender);
            if (!success)
            {
                ModelState.AddModelError(string.Empty, "A user with this email already exists.");
                return View(model);
            }

            // Auto-login after successful registration
            await _authService.LoginAsync(HttpContext, model.Email, model.Password, false);

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _authService.LogoutAsync(HttpContext);
            return RedirectToAction("Index", "Home");
        }

        [Authorize]
        public async Task<IActionResult> Profile()
        {
            var user = await _authService.GetCurrentUserAsync(HttpContext);
            if (user == null)
            {
                return RedirectToAction("Login");
            }

            var profileModel = new ProfileViewModel
            {
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                PhoneNumber = user.PhoneNumber,
                Gender = user.Gender,
                Addresses = user.Addresses
            };

            return View(profileModel);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(ProfileViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _authService.GetCurrentUserAsync(HttpContext);
            if (user == null)
            {
                return RedirectToAction("Login");
            }

            await _userService.UpdateProfileAsync(user.Id, model.FirstName, model.LastName, model.PhoneNumber, model.Gender);
            
            TempData["Success"] = "Profile updated successfully!";
            return RedirectToAction("Profile");
        }

        [HttpGet]
        [Authorize]
        public IActionResult ChangePassword()
        {
            return View(new ChangePasswordViewModel());
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _authService.GetCurrentUserAsync(HttpContext);
            if (user == null)
            {
                return RedirectToAction("Login");
            }

            var success = await _userService.ChangePasswordAsync(user.Id, model.CurrentPassword, model.NewPassword);
            if (!success)
            {
                ModelState.AddModelError(string.Empty, "Current password is incorrect.");
                return View(model);
            }

            TempData["Success"] = "Password changed successfully!";
            return RedirectToAction("Profile");
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}