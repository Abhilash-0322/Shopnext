using MongoDB.Driver;
using MyMvcApp.Configuration;
using MyMvcApp.Models;
using Microsoft.Extensions.Options;

namespace MyMvcApp.Data
{
    public class MongoDbContext
    {
        private readonly IMongoDatabase _database;

        public MongoDbContext(IOptions<MongoDbSettings> settings)
        {
            var client = new MongoClient(settings.Value.ConnectionString);
            _database = client.GetDatabase(settings.Value.DatabaseName);
        }

        public IMongoCollection<Product> Products => _database.GetCollection<Product>("products");
        public IMongoCollection<Category> Categories => _database.GetCollection<Category>("categories");
        public IMongoCollection<User> Users => _database.GetCollection<User>("users");
        public IMongoCollection<Order> Orders => _database.GetCollection<Order>("orders");
        public IMongoCollection<CartItem> CartItems => _database.GetCollection<CartItem>("cartItems");
    }
}