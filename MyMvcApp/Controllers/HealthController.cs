using Microsoft.AspNetCore.Mvc;
using MyMvcApp.Data;
using MyMvcApp.Models;
using MongoDB.Driver;

namespace MyMvcApp.Controllers
{
    public class HealthController : Controller
    {
        private readonly MongoDbContext _context;

        public HealthController(MongoDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                // Test database connection by trying to access a collection
                var productsCollection = _context.Products;
                var productCount = await productsCollection.CountDocumentsAsync(FilterDefinition<Product>.Empty);
                
                ViewBag.Status = "Connected";
                ViewBag.DatabaseName = "EcommerceDb";
                ViewBag.Collections = new List<string> { "products", "categories", "users", "orders", "cartItems" };
                ViewBag.ProductCount = productCount;
                ViewBag.ConnectionString = "Connection successful";
                
                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Status = "Failed";
                ViewBag.Error = ex.Message;
                ViewBag.ConnectionString = "Connection failed";
                
                return View();
            }
        }
    }
}