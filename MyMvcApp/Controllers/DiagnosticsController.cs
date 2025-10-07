using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyMvcApp.Services;
using MyMvcApp.Data;
using MongoDB.Driver;

namespace MyMvcApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DiagnosticsController : Controller
    {
        private readonly MongoDbContext _context;
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;
        private readonly ILogger<DiagnosticsController> _logger;

        public DiagnosticsController(MongoDbContext context, IProductService productService, 
            ICategoryService categoryService, ILogger<DiagnosticsController> logger)
        {
            _context = context;
            _productService = productService;
            _categoryService = categoryService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var diagnostics = new
            {
                DatabaseConnected = await TestDatabaseConnection(),
                ProductCount = await GetProductCount(),
                CategoryCount = await GetCategoryCount(),
                Collections = await GetCollectionInfo()
            };

            return Json(diagnostics);
        }

        private async Task<bool> TestDatabaseConnection()
        {
            try
            {
                await _context.Products.CountDocumentsAsync(FilterDefinition<MyMvcApp.Models.Product>.Empty);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Database connection failed");
                return false;
            }
        }

        private async Task<long> GetProductCount()
        {
            try
            {
                return await _context.Products.CountDocumentsAsync(FilterDefinition<MyMvcApp.Models.Product>.Empty);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get product count");
                return -1;
            }
        }

        private async Task<long> GetCategoryCount()
        {
            try
            {
                return await _context.Categories.CountDocumentsAsync(FilterDefinition<MyMvcApp.Models.Category>.Empty);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get category count");
                return -1;
            }
        }

        private async Task<object> GetCollectionInfo()
        {
            try
            {
                var database = _context.Products.Database;
                var collections = await database.ListCollectionNamesAsync();
                var collectionList = await collections.ToListAsync();
                
                return new
                {
                    Collections = collectionList,
                    DatabaseName = database.DatabaseNamespace.DatabaseName
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get collection info");
                return new { Error = ex.Message };
            }
        }

        public async Task<IActionResult> TestSeed()
        {
            try
            {
                _logger.LogInformation("Testing seed operation...");
                
                // Create a single test product
                var testProduct = new MyMvcApp.Models.Product
                {
                    Title = "Test Product",
                    Description = "This is a test product to verify database connectivity",
                    Price = 9.99m,
                    Category = "Test",
                    Image = "https://via.placeholder.com/300x300/007bff/ffffff?text=Test",
                    Stock = 10,
                    Brand = "TestBrand",
                    SKU = "TEST001"
                };

                var createdProduct = await _productService.CreateProductAsync(testProduct);
                
                return Json(new { 
                    Success = true, 
                    Message = "Test product created successfully", 
                    ProductId = createdProduct.Id 
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Test seed failed");
                return Json(new { 
                    Success = false, 
                    Message = ex.Message,
                    StackTrace = ex.StackTrace
                });
            }
        }
    }
}