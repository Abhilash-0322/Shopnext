using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MyMvcApp.Models;
using MyMvcApp.Services;

namespace MyMvcApp.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;
    private readonly IAuthService _authService;

    public HomeController(ILogger<HomeController> logger, IProductService productService, ICategoryService categoryService, IAuthService authService)
    {
        _logger = logger;
        _productService = productService;
        _categoryService = categoryService;
        _authService = authService;
    }

    public async Task<IActionResult> Index()
    {
        List<Product> featuredProducts;
        
        // Check if user is logged in and get gender-specific products
        if (User.Identity?.IsAuthenticated == true)
        {
            var currentUser = await _authService.GetCurrentUserAsync(HttpContext);
            
            if (currentUser != null && currentUser.Gender != Gender.NotSpecified)
            {
                featuredProducts = await _productService.GetProductsByGenderAsync(currentUser.Gender);
            }
            else
            {
                featuredProducts = await _productService.GetAllProductsAsync();
            }
        }
        else
        {
            featuredProducts = await _productService.GetAllProductsAsync();
        }
        
        var categories = await _categoryService.GetAllCategoriesAsync();
        
        ViewBag.FeaturedProducts = featuredProducts.Take(8).ToList();
        ViewBag.Categories = categories.Take(6).ToList();
        
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
