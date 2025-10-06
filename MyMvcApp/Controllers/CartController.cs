using Microsoft.AspNetCore.Mvc;
using MyMvcApp.Services;

namespace MyMvcApp.Controllers
{
    public class CartController : Controller
    {
        private readonly ICartService _cartService;
        private readonly IAuthService _authService;

        public CartController(ICartService cartService, IAuthService authService)
        {
            _cartService = cartService;
            _authService = authService;
        }

        public async Task<IActionResult> Index()
        {
            var sessionId = HttpContext.Session.Id;
            var user = await _authService.GetCurrentUserAsync(HttpContext);
            var cart = await _cartService.GetCartAsync(sessionId, user?.Id);

            return View(cart);
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart(string productId, int quantity = 1)
        {
            var sessionId = HttpContext.Session.Id;
            var user = await _authService.GetCurrentUserAsync(HttpContext);

            await _cartService.AddToCartAsync(sessionId, productId, quantity, user?.Id);

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                var cart = await _cartService.GetCartAsync(sessionId, user?.Id);
                return Json(new { success = true, totalItems = cart.TotalItems });
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> UpdateQuantity(string productId, int quantity)
        {
            var sessionId = HttpContext.Session.Id;
            var user = await _authService.GetCurrentUserAsync(HttpContext);

            await _cartService.UpdateCartItemAsync(sessionId, productId, quantity, user?.Id);

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                var cart = await _cartService.GetCartAsync(sessionId, user?.Id);
                var item = cart.Items.FirstOrDefault(i => i.ProductId == productId);
                return Json(new 
                { 
                    success = true, 
                    itemTotal = item != null ? item.Product.Price * item.Quantity : 0,
                    subtotal = cart.Subtotal,
                    totalItems = cart.TotalItems
                });
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> RemoveFromCart(string productId)
        {
            var sessionId = HttpContext.Session.Id;
            var user = await _authService.GetCurrentUserAsync(HttpContext);

            await _cartService.RemoveFromCartAsync(sessionId, productId, user?.Id);

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                var cart = await _cartService.GetCartAsync(sessionId, user?.Id);
                return Json(new 
                { 
                    success = true, 
                    subtotal = cart.Subtotal,
                    totalItems = cart.TotalItems
                });
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> ClearCart()
        {
            var sessionId = HttpContext.Session.Id;
            var user = await _authService.GetCurrentUserAsync(HttpContext);

            await _cartService.ClearCartAsync(sessionId, user?.Id);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> GetCartItemCount()
        {
            var sessionId = HttpContext.Session.Id;
            var user = await _authService.GetCurrentUserAsync(HttpContext);
            var cart = await _cartService.GetCartAsync(sessionId, user?.Id);

            return Json(new { count = cart.TotalItems });
        }
    }
}