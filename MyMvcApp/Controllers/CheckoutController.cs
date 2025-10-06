using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyMvcApp.Models;
using MyMvcApp.Models.ViewModels;
using MyMvcApp.Services;

namespace MyMvcApp.Controllers
{
    [Authorize]
    public class CheckoutController : Controller
    {
        private readonly ICartService _cartService;
        private readonly IOrderService _orderService;
        private readonly IAuthService _authService;

        public CheckoutController(ICartService cartService, IOrderService orderService, IAuthService authService)
        {
            _cartService = cartService;
            _orderService = orderService;
            _authService = authService;
        }

        public async Task<IActionResult> Index()
        {
            var sessionId = HttpContext.Session.Id;
            var user = await _authService.GetCurrentUserAsync(HttpContext);
            var cart = await _cartService.GetCartAsync(sessionId, user?.Id);

            if (!cart.Items.Any())
            {
                return RedirectToAction("Index", "Cart");
            }

            var checkoutViewModel = new CheckoutViewModel
            {
                Cart = cart,
                ShippingAddress = user?.Addresses.FirstOrDefault(a => a.IsDefault) ?? new Address()
            };

            return View(checkoutViewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceOrder(CheckoutViewModel model)
        {
            var user = await _authService.GetCurrentUserAsync(HttpContext);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var sessionId = HttpContext.Session.Id;
            var cart = await _cartService.GetCartAsync(sessionId, user.Id);

            if (!cart.Items.Any())
            {
                return RedirectToAction("Index", "Cart");
            }

            // Create order
            var order = new Order
            {
                UserId = user.Id,
                CustomerEmail = user.Email,
                ShippingAddress = model.ShippingAddress,
                BillingAddress = model.UseSameAddressForBilling ? model.ShippingAddress : model.BillingAddress,
                PaymentMethod = model.PaymentMethod,
                Notes = model.Notes,
                Subtotal = cart.Subtotal,
                TaxAmount = cart.Subtotal * 0.08m, // 8% tax
                ShippingAmount = cart.Subtotal > 50 ? 0 : 10, // Free shipping over $50
                TotalAmount = cart.Subtotal + (cart.Subtotal * 0.08m) + (cart.Subtotal > 50 ? 0 : 10),
                Items = cart.Items.Select(item => new OrderItem
                {
                    ProductId = item.ProductId,
                    ProductTitle = item.Product.Title,
                    ProductImage = item.Product.Image,
                    Price = item.Product.Price,
                    Quantity = item.Quantity,
                    TotalPrice = item.Product.Price * item.Quantity
                }).ToList()
            };

            await _orderService.CreateOrderAsync(order);

            // Clear the cart
            await _cartService.ClearCartAsync(sessionId, user.Id);

            return RedirectToAction("OrderConfirmation", new { orderNumber = order.OrderNumber });
        }

        public async Task<IActionResult> OrderConfirmation(string orderNumber)
        {
            var order = await _orderService.GetOrderByOrderNumberAsync(orderNumber);
            if (order == null)
            {
                return NotFound();
            }

            var user = await _authService.GetCurrentUserAsync(HttpContext);
            if (user == null || order.UserId != user.Id)
            {
                return Forbid();
            }

            return View(order);
        }
    }

    [Authorize]
    public class OrdersController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly IAuthService _authService;

        public OrdersController(IOrderService orderService, IAuthService authService)
        {
            _orderService = orderService;
            _authService = authService;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _authService.GetCurrentUserAsync(HttpContext);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var orders = await _orderService.GetOrdersByUserIdAsync(user.Id);
            return View(orders);
        }

        public async Task<IActionResult> Details(string id)
        {
            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null)
            {
                return NotFound();
            }

            var user = await _authService.GetCurrentUserAsync(HttpContext);
            if (user == null || order.UserId != user.Id)
            {
                return Forbid();
            }

            return View(order);
        }
    }
}