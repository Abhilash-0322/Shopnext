using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyMvcApp.Models;
using MyMvcApp.Services;

namespace MyMvcApp.Controllers
{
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

                // Seed products and categories from API
                await _productApiService.SeedDatabaseAsync();

                // Create default admin user
                await CreateDefaultAdmin();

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

        private async Task CreateDefaultAdmin()
        {
            var adminEmail = "admin@ecommerce.com";
            var existingAdmin = await _userService.GetUserByEmailAsync(adminEmail);
            
            if (existingAdmin == null)
            {
                var adminUser = new User
                {
                    Email = adminEmail,
                    FirstName = "Admin",
                    LastName = "User",
                    PhoneNumber = "123-456-7890",
                    Role = UserRole.Admin
                };

                await _userService.CreateUserAsync(adminUser, "Admin123!");
                Console.WriteLine($"Default admin user created: {adminEmail} / Admin123!");
            }
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}