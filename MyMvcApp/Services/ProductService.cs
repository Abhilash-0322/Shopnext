using MongoDB.Driver;
using MyMvcApp.Data;
using MyMvcApp.Models;

namespace MyMvcApp.Services
{
    public interface IProductService
    {
        Task<List<Product>> GetAllProductsAsync();
        Task<Product?> GetProductByIdAsync(string id);
        Task<List<Product>> GetProductsByCategoryAsync(string category);
        Task<List<Product>> SearchProductsAsync(string searchTerm);
        Task<(List<Product> Products, int TotalCount)> GetProductsPagedAsync(int page, int pageSize, string? category = null, string? searchTerm = null, decimal? minPrice = null, decimal? maxPrice = null, string sortBy = "name");
        Task<Product> CreateProductAsync(Product product);
        Task UpdateProductAsync(string id, Product product);
        Task DeleteProductAsync(string id);
        Task<List<string>> GetDistinctCategoriesAsync();
        Task ClearAllProductsAsync();
        Task<int> RemoveDuplicateProductsAsync();
        Task<List<Product>> GetProductsByGenderAsync(Gender gender);
        Task<(List<Product> Products, int TotalCount)> GetProductsPagedByGenderAsync(int page, int pageSize, Gender gender, string? category = null, string? searchTerm = null, decimal? minPrice = null, decimal? maxPrice = null, string sortBy = "name");
    }

    public class ProductService : IProductService
    {
        private readonly MongoDbContext _context;

        public ProductService(MongoDbContext context)
        {
            _context = context;
        }

        public async Task<List<Product>> GetAllProductsAsync()
        {
            return await _context.Products.Find(p => p.IsActive).ToListAsync();
        }

        public async Task<Product?> GetProductByIdAsync(string id)
        {
            return await _context.Products.Find(p => p.Id == id && p.IsActive).FirstOrDefaultAsync();
        }

        public async Task<List<Product>> GetProductsByCategoryAsync(string category)
        {
            return await _context.Products.Find(p => p.Category.ToLower() == category.ToLower() && p.IsActive).ToListAsync();
        }

        public async Task<List<Product>> SearchProductsAsync(string searchTerm)
        {
            var filter = Builders<Product>.Filter.And(
                Builders<Product>.Filter.Eq(p => p.IsActive, true),
                Builders<Product>.Filter.Or(
                    Builders<Product>.Filter.Regex(p => p.Title, new MongoDB.Bson.BsonRegularExpression(searchTerm, "i")),
                    Builders<Product>.Filter.Regex(p => p.Description, new MongoDB.Bson.BsonRegularExpression(searchTerm, "i")),
                    Builders<Product>.Filter.Regex(p => p.Category, new MongoDB.Bson.BsonRegularExpression(searchTerm, "i"))
                )
            );

            return await _context.Products.Find(filter).ToListAsync();
        }

        public async Task<(List<Product> Products, int TotalCount)> GetProductsPagedAsync(int page, int pageSize, string? category = null, string? searchTerm = null, decimal? minPrice = null, decimal? maxPrice = null, string sortBy = "name")
        {
            var filterBuilder = Builders<Product>.Filter;
            var filters = new List<FilterDefinition<Product>>
            {
                filterBuilder.Eq(p => p.IsActive, true)
            };

            if (!string.IsNullOrEmpty(category))
            {
                filters.Add(filterBuilder.Eq(p => p.Category, category));
            }

            if (!string.IsNullOrEmpty(searchTerm))
            {
                filters.Add(filterBuilder.Or(
                    filterBuilder.Regex(p => p.Title, new MongoDB.Bson.BsonRegularExpression(searchTerm, "i")),
                    filterBuilder.Regex(p => p.Description, new MongoDB.Bson.BsonRegularExpression(searchTerm, "i"))
                ));
            }

            if (minPrice.HasValue)
            {
                filters.Add(filterBuilder.Gte(p => p.Price, minPrice.Value));
            }

            if (maxPrice.HasValue)
            {
                filters.Add(filterBuilder.Lte(p => p.Price, maxPrice.Value));
            }

            var combinedFilter = filterBuilder.And(filters);

            var sortDefinition = sortBy.ToLower() switch
            {
                "price_asc" => Builders<Product>.Sort.Ascending(p => p.Price),
                "price_desc" => Builders<Product>.Sort.Descending(p => p.Price),
                "rating" => Builders<Product>.Sort.Descending(p => p.Rating.Rate),
                "newest" => Builders<Product>.Sort.Descending(p => p.CreatedAt),
                _ => Builders<Product>.Sort.Ascending(p => p.Title)
            };

            var totalCount = await _context.Products.CountDocumentsAsync(combinedFilter);
            var products = await _context.Products
                .Find(combinedFilter)
                .Sort(sortDefinition)
                .Skip((page - 1) * pageSize)
                .Limit(pageSize)
                .ToListAsync();

            return (products, (int)totalCount);
        }

        public async Task<Product> CreateProductAsync(Product product)
        {
            await _context.Products.InsertOneAsync(product);
            return product;
        }

        public async Task UpdateProductAsync(string id, Product product)
        {
            product.UpdatedAt = DateTime.UtcNow;
            await _context.Products.ReplaceOneAsync(p => p.Id == id, product);
        }

        public async Task DeleteProductAsync(string id)
        {
            await _context.Products.UpdateOneAsync(
                p => p.Id == id,
                Builders<Product>.Update.Set(p => p.IsActive, false)
            );
        }

        public async Task<List<string>> GetDistinctCategoriesAsync()
        {
            var categories = await _context.Products
                .Distinct(p => p.Category, Builders<Product>.Filter.Eq(p => p.IsActive, true))
                .ToListAsync();
            
            return categories.Where(c => !string.IsNullOrEmpty(c)).ToList();
        }

        public async Task ClearAllProductsAsync()
        {
            await _context.Products.DeleteManyAsync(Builders<Product>.Filter.Empty);
        }

        public async Task<int> RemoveDuplicateProductsAsync()
        {
            var allProducts = await _context.Products.Find(Builders<Product>.Filter.Empty).ToListAsync();
            var duplicateGroups = allProducts
                .GroupBy(p => new { p.Title, p.Category, p.Price })
                .Where(g => g.Count() > 1)
                .ToList();

            int removedCount = 0;
            foreach (var group in duplicateGroups)
            {
                var duplicates = group.OrderBy(p => p.CreatedAt).Skip(1); // Keep the first one, remove the rest
                foreach (var duplicate in duplicates)
                {
                    await _context.Products.DeleteOneAsync(p => p.Id == duplicate.Id);
                    removedCount++;
                }
            }

            return removedCount;
        }

        public async Task<List<Product>> GetProductsByGenderAsync(Gender gender)
        {
            var filter = Builders<Product>.Filter.Eq(p => p.IsActive, true);
            
            if (gender == Gender.Female)
            {
                // Show women's clothing and jewelry for female users
                var genderFilter = Builders<Product>.Filter.Or(
                    Builders<Product>.Filter.Regex(p => p.Category, new MongoDB.Bson.BsonRegularExpression("women", "i")),
                    Builders<Product>.Filter.Regex(p => p.Category, new MongoDB.Bson.BsonRegularExpression("jewelry", "i")),
                    Builders<Product>.Filter.Regex(p => p.Category, new MongoDB.Bson.BsonRegularExpression("jewelery", "i"))
                );
                filter = Builders<Product>.Filter.And(filter, genderFilter);
            }
            else if (gender == Gender.Male)
            {
                // Show men's clothing and electronics for male users
                var genderFilter = Builders<Product>.Filter.Or(
                    Builders<Product>.Filter.Regex(p => p.Category, new MongoDB.Bson.BsonRegularExpression("men", "i")),
                    Builders<Product>.Filter.Regex(p => p.Category, new MongoDB.Bson.BsonRegularExpression("electronics", "i"))
                );
                filter = Builders<Product>.Filter.And(filter, genderFilter);
            }
            // For Gender.Other or Gender.NotSpecified, show all products

            return await _context.Products.Find(filter).ToListAsync();
        }

        public async Task<(List<Product> Products, int TotalCount)> GetProductsPagedByGenderAsync(int page, int pageSize, Gender gender, string? category = null, string? searchTerm = null, decimal? minPrice = null, decimal? maxPrice = null, string sortBy = "name")
        {
            var filterBuilder = Builders<Product>.Filter;
            var filters = new List<FilterDefinition<Product>>
            {
                filterBuilder.Eq(p => p.IsActive, true)
            };

            // Apply gender filter
            if (gender == Gender.Female)
            {
                var genderFilter = filterBuilder.Or(
                    filterBuilder.Regex(p => p.Category, new MongoDB.Bson.BsonRegularExpression("women", "i")),
                    filterBuilder.Regex(p => p.Category, new MongoDB.Bson.BsonRegularExpression("jewelry", "i")),
                    filterBuilder.Regex(p => p.Category, new MongoDB.Bson.BsonRegularExpression("jewelery", "i"))
                );
                filters.Add(genderFilter);
            }
            else if (gender == Gender.Male)
            {
                var genderFilter = filterBuilder.Or(
                    filterBuilder.Regex(p => p.Category, new MongoDB.Bson.BsonRegularExpression("men", "i")),
                    filterBuilder.Regex(p => p.Category, new MongoDB.Bson.BsonRegularExpression("electronics", "i"))
                );
                filters.Add(genderFilter);
            }

            // Apply other filters
            if (!string.IsNullOrEmpty(category))
            {
                filters.Add(filterBuilder.Eq(p => p.Category, category));
            }

            if (!string.IsNullOrEmpty(searchTerm))
            {
                filters.Add(filterBuilder.Or(
                    filterBuilder.Regex(p => p.Title, new MongoDB.Bson.BsonRegularExpression(searchTerm, "i")),
                    filterBuilder.Regex(p => p.Description, new MongoDB.Bson.BsonRegularExpression(searchTerm, "i"))
                ));
            }

            if (minPrice.HasValue)
            {
                filters.Add(filterBuilder.Gte(p => p.Price, minPrice.Value));
            }

            if (maxPrice.HasValue)
            {
                filters.Add(filterBuilder.Lte(p => p.Price, maxPrice.Value));
            }

            var combinedFilter = filterBuilder.And(filters);

            var sortDefinition = sortBy.ToLower() switch
            {
                "price_asc" => Builders<Product>.Sort.Ascending(p => p.Price),
                "price_desc" => Builders<Product>.Sort.Descending(p => p.Price),
                "rating" => Builders<Product>.Sort.Descending(p => p.Rating.Rate),
                "newest" => Builders<Product>.Sort.Descending(p => p.CreatedAt),
                _ => Builders<Product>.Sort.Ascending(p => p.Title)
            };

            var totalCount = await _context.Products.CountDocumentsAsync(combinedFilter);
            var products = await _context.Products
                .Find(combinedFilter)
                .Sort(sortDefinition)
                .Skip((page - 1) * pageSize)
                .Limit(pageSize)
                .ToListAsync();

            return (products, (int)totalCount);
        }
    }
}