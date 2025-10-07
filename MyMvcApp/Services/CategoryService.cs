using MongoDB.Driver;
using MyMvcApp.Data;
using MyMvcApp.Models;

namespace MyMvcApp.Services
{
    public interface ICategoryService
    {
        Task<List<Category>> GetAllCategoriesAsync();
        Task<Category?> GetCategoryByIdAsync(string id);
        Task<Category?> GetCategoryBySlugAsync(string slug);
        Task<Category> CreateCategoryAsync(Category category);
        Task UpdateCategoryAsync(string id, Category category);
        Task DeleteCategoryAsync(string id);
        Task ClearAllCategoriesAsync();
    }

    public class CategoryService : ICategoryService
    {
        private readonly MongoDbContext _context;

        public CategoryService(MongoDbContext context)
        {
            _context = context;
        }

        public async Task<List<Category>> GetAllCategoriesAsync()
        {
            return await _context.Categories
                .Find(c => c.IsActive)
                .SortBy(c => c.SortOrder)
                .ThenBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<Category?> GetCategoryByIdAsync(string id)
        {
            return await _context.Categories.Find(c => c.Id == id && c.IsActive).FirstOrDefaultAsync();
        }

        public async Task<Category?> GetCategoryBySlugAsync(string slug)
        {
            return await _context.Categories.Find(c => c.Slug == slug && c.IsActive).FirstOrDefaultAsync();
        }

        public async Task<Category> CreateCategoryAsync(Category category)
        {
            category.Slug = GenerateSlug(category.Name);
            await _context.Categories.InsertOneAsync(category);
            return category;
        }

        public async Task UpdateCategoryAsync(string id, Category category)
        {
            category.UpdatedAt = DateTime.UtcNow;
            category.Slug = GenerateSlug(category.Name);
            await _context.Categories.ReplaceOneAsync(c => c.Id == id, category);
        }

        public async Task DeleteCategoryAsync(string id)
        {
            await _context.Categories.UpdateOneAsync(
                c => c.Id == id,
                Builders<Category>.Update.Set(c => c.IsActive, false)
            );
        }

        public async Task ClearAllCategoriesAsync()
        {
            await _context.Categories.DeleteManyAsync(Builders<Category>.Filter.Empty);
        }

        private string GenerateSlug(string name)
        {
            return name.ToLower()
                .Replace(" ", "-")
                .Replace("&", "and")
                .Replace(",", "")
                .Replace("'", "")
                .Replace("\"", "");
        }
    }
}