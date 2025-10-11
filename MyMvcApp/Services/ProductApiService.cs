using MyMvcApp.Models;
using MyMvcApp.Configuration;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace MyMvcApp.Services
{
    public interface IProductApiService
    {
        Task<List<Product>> FetchProductsFromApiAsync();
        Task<List<Category>> FetchCategoriesFromApiAsync();
        Task SeedDatabaseAsync();
    }

    public class ProductApiService : IProductApiService
    {
        private readonly HttpClient _httpClient;
        private readonly ProductApiSettings _settings;
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;
        private readonly IUserService _userService;
        private readonly ILogger<ProductApiService> _logger;

        public ProductApiService(HttpClient httpClient, IOptions<ProductApiSettings> settings, 
            IProductService productService, ICategoryService categoryService, IUserService userService, ILogger<ProductApiService> logger)
        {
            _httpClient = httpClient;
            _settings = settings.Value;
            _productService = productService;
            _categoryService = categoryService;
            _userService = userService;
            _logger = logger;
        }

        public async Task<List<Product>> FetchProductsFromApiAsync()
        {
            var allProducts = new List<Product>();
            
            try
            {
                _logger.LogInformation("Fetching products from FakeStore API...");
                
                // Fetch from FakeStore API
                var fakeStoreProducts = await FetchFromFakeStoreAsync();
                allProducts.AddRange(fakeStoreProducts);
                
                // Generate additional synthetic products for more variety
                var syntheticProducts = GenerateSyntheticProducts(100); // Generate 100 additional products
                allProducts.AddRange(syntheticProducts);
                
                _logger.LogInformation($"Total products fetched: {allProducts.Count}");
                return allProducts;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching products from API");
                
                // Fallback: generate synthetic products if API fails
                _logger.LogInformation("API failed, generating synthetic products as fallback...");
                return GenerateSyntheticProducts(50);
            }
        }

        private async Task<List<Product>> FetchFromFakeStoreAsync()
        {
            var response = await _httpClient.GetAsync($"{_settings.BaseUrl}/products");
            response.EnsureSuccessStatusCode();
            
            var json = await response.Content.ReadAsStringAsync();
            var apiProducts = JsonSerializer.Deserialize<List<FakeStoreProduct>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            var products = new List<Product>();
            foreach (var apiProduct in apiProducts ?? new List<FakeStoreProduct>())
            {
                var product = new Product
                {
                    Title = apiProduct.Title,
                    Description = apiProduct.Description,
                    Price = (decimal)apiProduct.Price,
                    Category = CapitalizeWords(apiProduct.Category),
                    CategoryId = null, // Will be set during seeding process
                    Image = apiProduct.Image,
                    Images = new List<string> { apiProduct.Image },
                    Rating = new ProductRating
                    {
                        Rate = apiProduct.Rating?.Rate ?? 0,
                        Count = apiProduct.Rating?.Count ?? 0
                    },
                    Stock = Random.Shared.Next(5, 100),
                    Brand = GenerateBrandName(apiProduct.Category),
                    SKU = $"FS{apiProduct.Id:D6}",
                    Tags = GenerateTags(apiProduct.Category, apiProduct.Title)
                };
                products.Add(product);
            }

            return products;
        }

        private List<Product> GenerateSyntheticProducts(int count)
        {
            var products = new List<Product>();
            var categories = new[] { "Electronics", "Jewelry", "Men's Clothing", "Women's Clothing", "Books", "Sports", "Home & Garden", "Beauty" };
            
            var productTemplates = new Dictionary<string, List<(string title, string desc, decimal minPrice, decimal maxPrice)>>
            {
                ["Electronics"] = new List<(string, string, decimal, decimal)>
                {
                    ("Wireless Bluetooth Headphones", "High-quality wireless headphones with noise cancellation", 29.99m, 199.99m),
                    ("Smart Watch", "Feature-rich smartwatch with health monitoring", 99.99m, 399.99m),
                    ("Laptop Computer", "High-performance laptop for work and gaming", 499.99m, 1999.99m),
                    ("Smartphone", "Latest smartphone with advanced camera features", 299.99m, 1199.99m),
                    ("Tablet", "Portable tablet perfect for reading and entertainment", 149.99m, 799.99m),
                    ("Gaming Console", "Next-generation gaming console", 299.99m, 599.99m),
                    ("Wireless Earbuds", "Compact wireless earbuds with premium sound", 49.99m, 249.99m),
                    ("4K Monitor", "Ultra HD monitor for professional work", 199.99m, 599.99m),
                    ("Mechanical Keyboard", "Premium mechanical keyboard for gaming", 79.99m, 299.99m),
                    ("Wireless Mouse", "Ergonomic wireless mouse with precision tracking", 19.99m, 99.99m)
                },
                ["Jewelry"] = new List<(string, string, decimal, decimal)>
                {
                    ("Diamond Ring", "Elegant diamond ring with premium setting", 199.99m, 2999.99m),
                    ("Gold Necklace", "Beautiful gold necklace for special occasions", 89.99m, 899.99m),
                    ("Silver Bracelet", "Stylish silver bracelet with modern design", 39.99m, 299.99m),
                    ("Pearl Earrings", "Classic pearl earrings for elegant style", 49.99m, 399.99m),
                    ("Watch", "Luxury watch with precision movement", 149.99m, 1499.99m),
                    ("Gemstone Pendant", "Beautiful gemstone pendant necklace", 69.99m, 499.99m),
                    ("Wedding Band", "Classic wedding band in various metals", 99.99m, 799.99m),
                    ("Charm Bracelet", "Customizable charm bracelet", 29.99m, 199.99m)
                },
                ["Men's Clothing"] = new List<(string, string, decimal, decimal)>
                {
                    ("Dress Shirt", "Professional dress shirt for business attire", 29.99m, 89.99m),
                    ("Jeans", "Comfortable denim jeans in various fits", 39.99m, 129.99m),
                    ("Suit Jacket", "Formal suit jacket for special occasions", 99.99m, 399.99m),
                    ("T-Shirt", "Comfortable cotton t-shirt in various colors", 14.99m, 39.99m),
                    ("Polo Shirt", "Classic polo shirt for casual wear", 24.99m, 69.99m),
                    ("Hoodie", "Comfortable hoodie for casual style", 34.99m, 89.99m),
                    ("Dress Pants", "Professional dress pants for business", 49.99m, 149.99m),
                    ("Casual Shorts", "Comfortable shorts for summer wear", 19.99m, 59.99m)
                },
                ["Women's Clothing"] = new List<(string, string, decimal, decimal)>
                {
                    ("Evening Dress", "Elegant evening dress for special occasions", 79.99m, 299.99m),
                    ("Blouse", "Professional blouse for business attire", 34.99m, 89.99m),
                    ("Skirt", "Stylish skirt in various lengths and styles", 29.99m, 79.99m),
                    ("Jeans", "Comfortable women's jeans in various fits", 39.99m, 129.99m),
                    ("Sweater", "Cozy sweater for cool weather", 44.99m, 119.99m),
                    ("Summer Dress", "Light and airy dress for warm weather", 39.99m, 99.99m),
                    ("Blazer", "Professional blazer for business wear", 69.99m, 199.99m),
                    ("Leggings", "Comfortable leggings for active wear", 19.99m, 49.99m)
                },
                ["Books"] = new List<(string, string, decimal, decimal)>
                {
                    ("Fiction Novel", "Bestselling fiction novel by renowned author", 12.99m, 29.99m),
                    ("Self-Help Book", "Inspirational self-help guide", 14.99m, 24.99m),
                    ("Cookbook", "Delicious recipes for home cooking", 19.99m, 39.99m),
                    ("Technical Manual", "Comprehensive technical reference guide", 29.99m, 79.99m),
                    ("Biography", "Inspiring biography of notable figure", 16.99m, 34.99m),
                    ("Travel Guide", "Complete travel guide for popular destinations", 18.99m, 32.99m)
                },
                ["Sports"] = new List<(string, string, decimal, decimal)>
                {
                    ("Running Shoes", "High-performance running shoes", 79.99m, 199.99m),
                    ("Yoga Mat", "Premium yoga mat for home practice", 24.99m, 69.99m),
                    ("Dumbbells", "Adjustable dumbbells for home gym", 49.99m, 199.99m),
                    ("Basketball", "Official size basketball", 19.99m, 49.99m),
                    ("Tennis Racket", "Professional tennis racket", 69.99m, 299.99m),
                    ("Fitness Tracker", "Advanced fitness tracking device", 99.99m, 299.99m)
                },
                ["Home & Garden"] = new List<(string, string, decimal, decimal)>
                {
                    ("Garden Tools Set", "Complete set of essential garden tools", 39.99m, 129.99m),
                    ("Decorative Vase", "Beautiful decorative vase for home", 24.99m, 89.99m),
                    ("Throw Pillow", "Comfortable throw pillow for couch", 14.99m, 39.99m),
                    ("Wall Art", "Modern wall art for home decoration", 29.99m, 149.99m),
                    ("Plant Pot", "Stylish pot for indoor plants", 12.99m, 49.99m),
                    ("Kitchen Appliance", "Useful kitchen appliance for cooking", 49.99m, 299.99m)
                },
                ["Beauty"] = new List<(string, string, decimal, decimal)>
                {
                    ("Skincare Set", "Complete skincare routine set", 39.99m, 149.99m),
                    ("Makeup Palette", "Professional makeup palette", 29.99m, 89.99m),
                    ("Hair Care Product", "Premium hair care treatment", 19.99m, 59.99m),
                    ("Perfume", "Luxury fragrance for special occasions", 49.99m, 199.99m),
                    ("Face Mask", "Rejuvenating face mask treatment", 14.99m, 39.99m),
                    ("Beauty Tool", "Professional beauty application tool", 24.99m, 79.99m)
                }
            };

            for (int i = 0; i < count; i++)
            {
                var category = categories[Random.Shared.Next(categories.Length)];
                var templates = productTemplates[category];
                var template = templates[Random.Shared.Next(templates.Count)];
                
                var price = Random.Shared.Next((int)(template.minPrice * 100), (int)(template.maxPrice * 100)) / 100m;
                var productNumber = Random.Shared.Next(1000, 9999);
                
                var product = new Product
                {
                    Title = $"{template.title} {productNumber}",
                    Description = template.desc + $" Model #{productNumber} with premium features and quality construction.",
                    Price = price,
                    Category = category,
                    CategoryId = null, // Will be set during seeding process
                    Image = GenerateProductImage(category),
                    Images = new List<string> { GenerateProductImage(category) },
                    Rating = new ProductRating
                    {
                        Rate = Math.Round(Random.Shared.NextDouble() * 4 + 1, 1), // 1.0 to 5.0
                        Count = Random.Shared.Next(10, 500)
                    },
                    Stock = Random.Shared.Next(5, 200),
                    Brand = GenerateBrandName(category),
                    SKU = $"SYN{productNumber}",
                    Tags = GenerateTags(category, template.title)
                };
                
                products.Add(product);
            }

            return products;
        }

        private string GenerateProductImage(string category)
        {
            var colors = new[] { "007bff", "28a745", "dc3545", "ffc107", "6c757d", "17a2b8", "6f42c1", "e83e8c" };
            var color = colors[Random.Shared.Next(colors.Length)];
            var categoryText = category.Replace(" ", "+").Replace("&", "and");
            return $"https://via.placeholder.com/400x300/{color}/ffffff?text={categoryText}";
        }

        public async Task<List<Category>> FetchCategoriesFromApiAsync()
        {
            var categories = new List<Category>();
            var sortOrder = 1;

            try
            {
                _logger.LogInformation("Fetching categories from FakeStore API...");
                
                var response = await _httpClient.GetAsync($"{_settings.BaseUrl}/products/categories");
                response.EnsureSuccessStatusCode();
                
                var json = await response.Content.ReadAsStringAsync();
                var apiCategories = JsonSerializer.Deserialize<List<string>>(json);

                foreach (var categoryName in apiCategories ?? new List<string>())
                {
                    var category = new Category
                    {
                        Name = CapitalizeWords(categoryName),
                        Description = GenerateCategoryDescription(categoryName),
                        Slug = categoryName.Replace(" ", "-").Replace("'", "").ToLower(),
                        Image = GenerateCategoryImage(categoryName),
                        SortOrder = sortOrder++
                    };
                    categories.Add(category);
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to fetch categories from API, using fallback categories");
            }

            // Add additional synthetic categories for more variety
            var additionalCategories = new[]
            {
                ("Books", "Books and literature for learning and entertainment"),
                ("Sports", "Sports equipment and athletic gear"),
                ("Home & Garden", "Home improvement and gardening supplies"),
                ("Beauty", "Beauty products and cosmetics")
            };

            foreach (var (name, description) in additionalCategories)
            {
                if (!categories.Any(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
                {
                    categories.Add(new Category
                    {
                        Name = name,
                        Description = description,
                        Slug = name.Replace(" ", "-").Replace("&", "and").ToLower(),
                        Image = GenerateCategoryImage(name),
                        SortOrder = sortOrder++
                    });
                }
            }

            _logger.LogInformation($"Total categories prepared: {categories.Count}");
            return categories;
        }

        public async Task SeedDatabaseAsync()
        {
            try
            {
                _logger.LogInformation("Starting database seeding process...");

                // Check current database state
                var existingProducts = await _productService.GetAllProductsAsync();
                var existingCategories = await _categoryService.GetAllCategoriesAsync();
                
                _logger.LogInformation($"Current database state: {existingProducts.Count} products, {existingCategories.Count} categories");

                // Clear existing data to prevent duplicates
                _logger.LogInformation("Clearing existing products and categories...");
                await _productService.ClearAllProductsAsync();
                await _categoryService.ClearAllCategoriesAsync();
                
                // Verify clearing was successful
                var remainingProducts = await _productService.GetAllProductsAsync();
                var remainingCategories = await _categoryService.GetAllCategoriesAsync();
                
                if (remainingProducts.Count > 0 || remainingCategories.Count > 0)
                {
                    _logger.LogWarning($"Database clearing incomplete: {remainingProducts.Count} products, {remainingCategories.Count} categories remain");
                }
                else
                {
                    _logger.LogInformation("Database cleared successfully - verified empty");
                }

                _logger.LogInformation("Fetching categories from API...");
                
                // Fetch and create categories first
                var categoriesData = await FetchCategoriesFromApiAsync();
                _logger.LogInformation($"Found {categoriesData.Count} categories to create");
                
                var createdCategories = new Dictionary<string, string>(); // name -> id mapping
                
                foreach (var category in categoriesData)
                {
                    try
                    {
                        var createdCategory = await _categoryService.CreateCategoryAsync(category);
                        createdCategories[category.Name.ToLower()] = createdCategory.Id;
                        _logger.LogInformation($"Created category: {category.Name} with ID: {createdCategory.Id}");
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, $"Failed to create category: {category.Name}");
                    }
                }

                _logger.LogInformation("Fetching products from API...");
                
                // Fetch and create products with proper category IDs
                var products = await FetchProductsFromApiAsync();
                _logger.LogInformation($"Found {products.Count} products to create");
                
                var successCount = 0;
                var failCount = 0;
                
                foreach (var product in products)
                {
                    try
                    {
                        // Set the CategoryId based on the category name
                        if (createdCategories.TryGetValue(product.Category.ToLower(), out var categoryId))
                        {
                            product.CategoryId = categoryId;
                        }
                        else
                        {
                            _logger.LogWarning($"Category '{product.Category}' not found for product '{product.Title}'. Setting CategoryId to null.");
                            product.CategoryId = null;
                        }

                        await _productService.CreateProductAsync(product);
                        successCount++;
                        
                        if (successCount % 10 == 0)
                        {
                            _logger.LogInformation($"Created {successCount} products so far...");
                        }
                    }
                    catch (Exception ex)
                    {
                        failCount++;
                        _logger.LogWarning(ex, $"Failed to create product: {product.Title}");
                    }
                }

                // Ensure admin user exists
                _logger.LogInformation("Ensuring admin user exists...");
                await _userService.EnsureAdminUserAsync();
                _logger.LogInformation("Admin user ensured.");

                _logger.LogInformation($"Database seeding completed! Created {categoriesData.Count} categories and {successCount} products. {failCount} products failed.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during database seeding");
                throw; // Re-throw to let the controller handle the error response
            }
        }

        private string CapitalizeWords(string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;

            return string.Join(" ", input.Split(' ')
                .Select(word => char.ToUpper(word[0]) + word.Substring(1).ToLower()));
        }

        private string GenerateBrandName(string category)
        {
            var brands = category.ToLower() switch
            {
                "electronics" => new[] { "TechPro", "ElectroMax", "DigitalCorp", "GadgetWorld", "SmartTech", "InnovateTech" },
                "jewelery" or "jewelry" => new[] { "LuxuryGems", "GoldenChain", "DiamondCraft", "ElegantJewels", "PreciousStone", "RoyalJewels" },
                "men's clothing" => new[] { "MaleStyle", "GentlemanWear", "ManFashion", "StyleKing", "UrbanGent", "ClassicMen" },
                "women's clothing" => new[] { "FemmeStyle", "ElegantWear", "ChicFashion", "StyleQueen", "ModernLady", "TrendyWomen" },
                "books" => new[] { "BookWorld", "ReadMore", "LiteraryPress", "KnowledgeBooks", "WisdomPublishing", "PageTurner" },
                "sports" => new[] { "SportsPro", "AthleteGear", "FitnessMaster", "ActiveLife", "ChampionSports", "EliteAthletics" },
                "home & garden" => new[] { "HomeComfort", "GardenPro", "LivingSpace", "CozyHome", "GreenThumb", "HomeStyle" },
                "beauty" => new[] { "BeautyMax", "GlowCosmetics", "PureBeauty", "RadiantSkin", "GlamourBeauty", "NaturalGlow" },
                _ => new[] { "GenericBrand", "QualityProducts", "PremiumGoods", "TopChoice", "TrustedBrand", "BestValue" }
            };

            return brands[Random.Shared.Next(brands.Length)];
        }

        private List<string> GenerateTags(string category, string title)
        {
            var tags = new List<string> { category };
            
            var commonTags = category.ToLower() switch
            {
                "electronics" => new[] { "technology", "gadgets", "digital", "innovation", "smart", "wireless" },
                "jewelery" or "jewelry" => new[] { "luxury", "accessories", "jewelry", "elegant", "precious", "gold", "silver" },
                "men's clothing" => new[] { "fashion", "style", "menswear", "clothing", "casual", "formal" },
                "women's clothing" => new[] { "fashion", "style", "womenswear", "clothing", "trendy", "elegant" },
                "books" => new[] { "reading", "literature", "education", "knowledge", "learning", "bestseller" },
                "sports" => new[] { "fitness", "athletic", "exercise", "training", "health", "active" },
                "home & garden" => new[] { "home", "garden", "decor", "lifestyle", "comfort", "design" },
                "beauty" => new[] { "skincare", "makeup", "cosmetics", "beauty", "care", "wellness" },
                _ => new[] { "quality", "premium", "popular", "bestseller", "recommended" }
            };

            // Add 2-3 random tags from the category-specific tags
            var selectedTags = commonTags.OrderBy(x => Random.Shared.Next()).Take(3);
            tags.AddRange(selectedTags);
            
            // Add some title-based tags
            if (title.Contains("Wireless", StringComparison.OrdinalIgnoreCase))
                tags.Add("wireless");
            if (title.Contains("Premium", StringComparison.OrdinalIgnoreCase))
                tags.Add("premium");
            if (title.Contains("Professional", StringComparison.OrdinalIgnoreCase))
                tags.Add("professional");
                
            return tags.Distinct().ToList();
        }

        private string GenerateCategoryDescription(string categoryName)
        {
            return categoryName.ToLower() switch
            {
                "electronics" => "Discover the latest in technology and electronics for your modern lifestyle.",
                "jewelery" => "Elegant jewelry and accessories to complement your style.",
                "jewelry" => "Elegant jewelry and accessories to complement your style.",
                "men's clothing" => "Quality clothing and fashion for the modern gentleman.",
                "women's clothing" => "Stylish and trendy clothing for the modern woman.",
                "books" => "Books and literature for learning, entertainment, and personal growth.",
                "sports" => "Sports equipment and athletic gear for active lifestyles.",
                "home & garden" => "Home improvement and gardening supplies for your living space.",
                "beauty" => "Beauty products and cosmetics for your personal care routine.",
                _ => $"High-quality {categoryName} products for your needs."
            };
        }

        private string GenerateCategoryImage(string categoryName)
        {
            return categoryName.ToLower() switch
            {
                "electronics" => "https://images.unsplash.com/photo-1498049794561-7780e7231661?w=400&h=300&fit=crop&crop=center",
                "jewelery" => "https://images.unsplash.com/photo-1515562141207-7a88fb7ce338?w=400&h=300&fit=crop&crop=center",
                "jewelry" => "https://images.unsplash.com/photo-1515562141207-7a88fb7ce338?w=400&h=300&fit=crop&crop=center",
                "men's clothing" => "https://images.unsplash.com/photo-1516257984-b1b4d707412e?w=400&h=300&fit=crop&crop=center",
                "women's clothing" => "https://images.unsplash.com/photo-1445205170230-053b83016050?w=400&h=300&fit=crop&crop=center",
                "books" => "https://images.unsplash.com/photo-1481627834876-b7833e8f5570?w=400&h=300&fit=crop&crop=center",
                "sports" => "https://images.unsplash.com/photo-1571019613454-1cb2f99b2d8b?w=400&h=300&fit=crop&crop=center",
                "home & garden" => "https://images.unsplash.com/photo-1586023492125-27b2c045efd7?w=400&h=300&fit=crop&crop=center",
                "beauty" => "https://images.unsplash.com/photo-1522335789203-aabd1fc54bc9?w=400&h=300&fit=crop&crop=center",
                _ => "https://images.unsplash.com/photo-1441986300917-64674bd600d8?w=400&h=300&fit=crop&crop=center"
            };
        }
    }

    // Helper class for deserializing FakeStore API response
    public class FakeStoreProduct
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public double Price { get; set; }
        public string Description { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Image { get; set; } = string.Empty;
        public FakeStoreRating? Rating { get; set; }
    }

    public class FakeStoreRating
    {
        public double Rate { get; set; }
        public int Count { get; set; }
    }
}