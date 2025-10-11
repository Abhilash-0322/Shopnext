using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyMvcApp.Models;
using MyMvcApp.Services;

namespace MyMvcApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class SeedController : Controller
    {
        private readonly IProductApiService _productApiService;
        private readonly IUserService _userService;

        public SeedController(IProductApiService productApiService, IUserService userService)
        {
            _productApiService = productApiService;
            _userService = userService;
        }

        public async Task<IActionResult> SeedDatabase()
        {
            try
            {
                var logger = HttpContext.RequestServices.GetRequiredService<ILogger<SeedController>>();
                logger.LogInformation("Starting database seeding from controller...");

                // Seed products and categories from API (includes admin user creation)
                await _productApiService.SeedDatabaseAsync();

                // Get final counts
                var productService = HttpContext.RequestServices.GetRequiredService<IProductService>();
                var categoryService = HttpContext.RequestServices.GetRequiredService<ICategoryService>();
                
                var products = await productService.GetAllProductsAsync();
                var categories = await categoryService.GetAllCategoriesAsync();

                var message = $"Database seeded successfully! Created {categories.Count} categories and {products.Count} products.";
                logger.LogInformation(message);

                return Json(new { 
                    success = true, 
                    message = message,
                    productCount = products.Count,
                    categoryCount = categories.Count
                });
            }
            catch (Exception ex)
            {
                var logger = HttpContext.RequestServices.GetRequiredService<ILogger<SeedController>>();
                logger.LogError(ex, "Error during database seeding");
                
                return Json(new { 
                    success = false, 
                    message = $"Error seeding database: {ex.Message}",
                    details = ex.StackTrace
                });
            }
        }



        public async Task<IActionResult> ClearDatabase()
        {
            try
            {
                var logger = HttpContext.RequestServices.GetRequiredService<ILogger<SeedController>>();
                logger.LogInformation("Starting database clearing from controller...");

                var productService = HttpContext.RequestServices.GetRequiredService<IProductService>();
                var categoryService = HttpContext.RequestServices.GetRequiredService<ICategoryService>();

                // Clear all data
                await productService.ClearAllProductsAsync();
                await categoryService.ClearAllCategoriesAsync();

                // Ensure admin user exists after clearing
                await _userService.EnsureAdminUserAsync();

                var message = "Database cleared successfully! Admin user has been preserved/recreated.";
                logger.LogInformation(message);

                return Json(new { 
                    success = true, 
                    message = message
                });
            }
            catch (Exception ex)
            {
                var logger = HttpContext.RequestServices.GetRequiredService<ILogger<SeedController>>();
                logger.LogError(ex, "Error during database clearing");
                
                return Json(new { 
                    success = false, 
                    message = $"Error clearing database: {ex.Message}",
                    details = ex.StackTrace
                });
            }
        }

        public async Task<IActionResult> RemoveDuplicates()
        {
            try
            {
                var logger = HttpContext.RequestServices.GetRequiredService<ILogger<SeedController>>();
                logger.LogInformation("Starting duplicate removal process...");

                var productService = HttpContext.RequestServices.GetRequiredService<IProductService>();
                
                var removedCount = await productService.RemoveDuplicateProductsAsync();
                
                var message = $"Duplicate removal completed! Removed {removedCount} duplicate products.";
                logger.LogInformation(message);

                return Json(new { 
                    success = true, 
                    message = message,
                    removedCount = removedCount
                });
            }
            catch (Exception ex)
            {
                var logger = HttpContext.RequestServices.GetRequiredService<ILogger<SeedController>>();
                logger.LogError(ex, "Error during duplicate removal");
                
                return Json(new { 
                    success = false, 
                    message = $"Error removing duplicates: {ex.Message}",
                    details = ex.StackTrace
                });
            }
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}