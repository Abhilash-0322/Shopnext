using Microsoft.AspNetCore.Mvc;
using MyMvcApp.Models;
using MyMvcApp.Models.ViewModels;
using MyMvcApp.Services;

namespace MyMvcApp.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;

        public ProductsController(IProductService productService, ICategoryService categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Index(string? category, string? search, int page = 1, string sortBy = "name", decimal? minPrice = null, decimal? maxPrice = null)
        {
            const int pageSize = 12;

            var categories = await _categoryService.GetAllCategoriesAsync();
            var (products, totalCount) = await _productService.GetProductsPagedAsync(
                page, pageSize, category, search, minPrice, maxPrice, sortBy);

            var viewModel = new ProductListViewModel
            {
                Products = products,
                Categories = categories,
                SelectedCategory = category,
                SearchQuery = search,
                CurrentPage = page,
                TotalPages = (int)Math.Ceiling((double)totalCount / pageSize),
                TotalProducts = totalCount,
                SortBy = sortBy,
                MinPrice = minPrice,
                MaxPrice = maxPrice
            };

            return View(viewModel);
        }

        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var product = await _productService.GetProductByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            // Get related products from the same category
            var relatedProducts = await _productService.GetProductsByCategoryAsync(product.Category);
            relatedProducts = relatedProducts.Where(p => p.Id != id).Take(4).ToList();

            ViewBag.RelatedProducts = relatedProducts;

            return View(product);
        }

        public async Task<IActionResult> Category(string slug)
        {
            if (string.IsNullOrEmpty(slug))
            {
                return NotFound();
            }

            var category = await _categoryService.GetCategoryBySlugAsync(slug);
            if (category == null)
            {
                return NotFound();
            }

            return RedirectToAction("Index", new { category = category.Name });
        }

        [HttpGet]
        public async Task<IActionResult> Search(string q)
        {
            if (string.IsNullOrEmpty(q))
            {
                return RedirectToAction("Index");
            }

            return RedirectToAction("Index", new { search = q });
        }

        public async Task<IActionResult> GetProductsByCategory(string category)
        {
            var products = await _productService.GetProductsByCategoryAsync(category);
            return Json(products);
        }
    }
}