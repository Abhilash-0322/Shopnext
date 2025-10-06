using MongoDB.Driver;
using MyMvcApp.Data;
using MyMvcApp.Models;

namespace MyMvcApp.Services
{
    public interface ICartService
    {
        Task<Cart> GetCartAsync(string sessionId, string? userId = null);
        Task AddToCartAsync(string sessionId, string productId, int quantity, string? userId = null);
        Task UpdateCartItemAsync(string sessionId, string productId, int quantity, string? userId = null);
        Task RemoveFromCartAsync(string sessionId, string productId, string? userId = null);
        Task ClearCartAsync(string sessionId, string? userId = null);
        Task MergeCartsAsync(string sessionId, string userId);
    }

    public class CartService : ICartService
    {
        private readonly MongoDbContext _context;
        private readonly IProductService _productService;

        public CartService(MongoDbContext context, IProductService productService)
        {
            _context = context;
            _productService = productService;
        }

        public async Task<Cart> GetCartAsync(string sessionId, string? userId = null)
        {
            var filter = userId != null 
                ? Builders<CartItem>.Filter.Eq(c => c.UserId, userId)
                : Builders<CartItem>.Filter.Eq(c => c.SessionId, sessionId);

            var cartItems = await _context.CartItems.Find(filter).ToListAsync();
            
            var cart = new Cart();
            
            foreach (var item in cartItems)
            {
                var product = await _productService.GetProductByIdAsync(item.ProductId);
                if (product != null)
                {
                    item.Product = product;
                    cart.Items.Add(item);
                }
            }

            return cart;
        }

        public async Task AddToCartAsync(string sessionId, string productId, int quantity, string? userId = null)
        {
            var filter = userId != null
                ? Builders<CartItem>.Filter.And(
                    Builders<CartItem>.Filter.Eq(c => c.UserId, userId),
                    Builders<CartItem>.Filter.Eq(c => c.ProductId, productId))
                : Builders<CartItem>.Filter.And(
                    Builders<CartItem>.Filter.Eq(c => c.SessionId, sessionId),
                    Builders<CartItem>.Filter.Eq(c => c.ProductId, productId));

            var existingItem = await _context.CartItems.Find(filter).FirstOrDefaultAsync();

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
                existingItem.UpdatedAt = DateTime.UtcNow;
                await _context.CartItems.ReplaceOneAsync(c => c.Id == existingItem.Id, existingItem);
            }
            else
            {
                var cartItem = new CartItem
                {
                    SessionId = sessionId,
                    UserId = userId,
                    ProductId = productId,
                    Quantity = quantity
                };
                await _context.CartItems.InsertOneAsync(cartItem);
            }
        }

        public async Task UpdateCartItemAsync(string sessionId, string productId, int quantity, string? userId = null)
        {
            var filter = userId != null
                ? Builders<CartItem>.Filter.And(
                    Builders<CartItem>.Filter.Eq(c => c.UserId, userId),
                    Builders<CartItem>.Filter.Eq(c => c.ProductId, productId))
                : Builders<CartItem>.Filter.And(
                    Builders<CartItem>.Filter.Eq(c => c.SessionId, sessionId),
                    Builders<CartItem>.Filter.Eq(c => c.ProductId, productId));

            if (quantity <= 0)
            {
                await _context.CartItems.DeleteOneAsync(filter);
            }
            else
            {
                await _context.CartItems.UpdateOneAsync(
                    filter,
                    Builders<CartItem>.Update
                        .Set(c => c.Quantity, quantity)
                        .Set(c => c.UpdatedAt, DateTime.UtcNow)
                );
            }
        }

        public async Task RemoveFromCartAsync(string sessionId, string productId, string? userId = null)
        {
            var filter = userId != null
                ? Builders<CartItem>.Filter.And(
                    Builders<CartItem>.Filter.Eq(c => c.UserId, userId),
                    Builders<CartItem>.Filter.Eq(c => c.ProductId, productId))
                : Builders<CartItem>.Filter.And(
                    Builders<CartItem>.Filter.Eq(c => c.SessionId, sessionId),
                    Builders<CartItem>.Filter.Eq(c => c.ProductId, productId));

            await _context.CartItems.DeleteOneAsync(filter);
        }

        public async Task ClearCartAsync(string sessionId, string? userId = null)
        {
            var filter = userId != null
                ? Builders<CartItem>.Filter.Eq(c => c.UserId, userId)
                : Builders<CartItem>.Filter.Eq(c => c.SessionId, sessionId);

            await _context.CartItems.DeleteManyAsync(filter);
        }

        public async Task MergeCartsAsync(string sessionId, string userId)
        {
            // Get session cart items
            var sessionItems = await _context.CartItems
                .Find(c => c.SessionId == sessionId && c.UserId == null)
                .ToListAsync();

            foreach (var sessionItem in sessionItems)
            {
                // Check if user already has this product in cart
                var userItem = await _context.CartItems
                    .Find(c => c.UserId == userId && c.ProductId == sessionItem.ProductId)
                    .FirstOrDefaultAsync();

                if (userItem != null)
                {
                    // Merge quantities
                    userItem.Quantity += sessionItem.Quantity;
                    userItem.UpdatedAt = DateTime.UtcNow;
                    await _context.CartItems.ReplaceOneAsync(c => c.Id == userItem.Id, userItem);
                }
                else
                {
                    // Move session item to user
                    sessionItem.UserId = userId;
                    sessionItem.UpdatedAt = DateTime.UtcNow;
                    await _context.CartItems.ReplaceOneAsync(c => c.Id == sessionItem.Id, sessionItem);
                }
            }

            // Remove session cart items that were not moved
            await _context.CartItems.DeleteManyAsync(c => c.SessionId == sessionId && c.UserId == null);
        }
    }
}