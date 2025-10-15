using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using MyMvcApp.Models;
using MyMvcApp.Services;
using System.Security.Claims;

namespace MyMvcApp.Services
{
    public interface IAuthService
    {
        Task<bool> LoginAsync(HttpContext context, string email, string password, bool rememberMe);
        Task LogoutAsync(HttpContext context);
        Task<bool> RegisterAsync(string email, string password, string firstName, string lastName, string phoneNumber, Gender gender = Gender.NotSpecified);
        Task<User?> GetCurrentUserAsync(HttpContext context);
        bool IsAuthenticated(HttpContext context);
        bool IsAdmin(HttpContext context);
    }

    public class AuthService : IAuthService
    {
        private readonly IUserService _userService;

        public AuthService(IUserService userService)
        {
            _userService = userService;
        }

        public async Task<bool> LoginAsync(HttpContext context, string email, string password, bool rememberMe)
        {
            var user = await _userService.GetUserByEmailAsync(email);
            if (user == null || !await _userService.ValidatePasswordAsync(user, password))
            {
                return false;
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, $"{user.FirstName} {user.LastName}"),
                new Claim(ClaimTypes.Role, user.Role.ToString())
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            var authProperties = new AuthenticationProperties
            {
                IsPersistent = rememberMe,
                ExpiresUtc = rememberMe ? DateTimeOffset.UtcNow.AddDays(30) : DateTimeOffset.UtcNow.AddMinutes(60)
            };

            await context.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, authProperties);
            await _userService.UpdateLastLoginAsync(user.Id);

            return true;
        }

        public async Task LogoutAsync(HttpContext context)
        {
            await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        }

        public async Task<bool> RegisterAsync(string email, string password, string firstName, string lastName, string phoneNumber, Gender gender = Gender.NotSpecified)
        {
            var existingUser = await _userService.GetUserByEmailAsync(email);
            if (existingUser != null)
            {
                return false;
            }

            var user = new User
            {
                Email = email,
                FirstName = firstName,
                LastName = lastName,
                PhoneNumber = phoneNumber,
                Gender = gender,
                Role = UserRole.Customer
            };

            await _userService.CreateUserAsync(user, password);
            return true;
        }

        public async Task<User?> GetCurrentUserAsync(HttpContext context)
        {
            if (!context.User.Identity?.IsAuthenticated == true)
            {
                return null;
            }

            var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return null;
            }

            return await _userService.GetUserByIdAsync(userId);
        }

        public bool IsAuthenticated(HttpContext context)
        {
            return context.User.Identity?.IsAuthenticated == true;
        }

        public bool IsAdmin(HttpContext context)
        {
            return context.User.IsInRole(UserRole.Admin.ToString());
        }
    }
}