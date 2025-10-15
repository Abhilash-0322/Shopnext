using MongoDB.Driver;
using MyMvcApp.Data;
using MyMvcApp.Models;
using System.Security.Cryptography;
using System.Text;

namespace MyMvcApp.Services
{
    public interface IUserService
    {
        Task<User?> GetUserByEmailAsync(string email);
        Task<User?> GetUserByIdAsync(string id);
        Task<User> CreateUserAsync(User user, string password);
        Task UpdateUserAsync(string id, User user);
        Task<bool> ValidatePasswordAsync(User user, string password);
        Task UpdateLastLoginAsync(string userId);
        Task<List<User>> GetAllUsersAsync();
        Task DeleteUserAsync(string id);
        Task EnsureAdminUserAsync();
        Task UpdateProfileAsync(string userId, string firstName, string lastName, string phoneNumber, Gender gender);
        Task<bool> ChangePasswordAsync(string userId, string currentPassword, string newPassword);
    }

    public class UserService : IUserService
    {
        private readonly MongoDbContext _context;

        public UserService(MongoDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await _context.Users.Find(u => u.Email.ToLower() == email.ToLower() && u.IsActive).FirstOrDefaultAsync();
        }

        public async Task<User?> GetUserByIdAsync(string id)
        {
            return await _context.Users.Find(u => u.Id == id && u.IsActive).FirstOrDefaultAsync();
        }

        public async Task<User> CreateUserAsync(User user, string password)
        {
            user.PasswordHash = HashPassword(password);
            await _context.Users.InsertOneAsync(user);
            return user;
        }

        public async Task UpdateUserAsync(string id, User user)
        {
            await _context.Users.ReplaceOneAsync(u => u.Id == id, user);
        }

        public async Task<bool> ValidatePasswordAsync(User user, string password)
        {
            return VerifyPassword(password, user.PasswordHash);
        }

        public async Task UpdateLastLoginAsync(string userId)
        {
            await _context.Users.UpdateOneAsync(
                u => u.Id == userId,
                Builders<User>.Update.Set(u => u.LastLoginAt, DateTime.UtcNow)
            );
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            return await _context.Users.Find(u => u.IsActive).ToListAsync();
        }

        public async Task DeleteUserAsync(string id)
        {
            await _context.Users.UpdateOneAsync(
                u => u.Id == id,
                Builders<User>.Update.Set(u => u.IsActive, false)
            );
        }

        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password + "salt"));
                return Convert.ToBase64String(hashedBytes);
            }
        }

        public async Task EnsureAdminUserAsync()
        {
            var adminEmail = "admin@example.com";
            var existingAdmin = await GetUserByEmailAsync(adminEmail);
            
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
                await CreateUserAsync(adminUser, "Admin123!");
            }
        }

        private bool VerifyPassword(string password, string hashedPassword)
        {
            var hashedInput = HashPassword(password);
            return hashedInput == hashedPassword;
        }

        public async Task UpdateProfileAsync(string userId, string firstName, string lastName, string phoneNumber, Gender gender)
        {
            var update = Builders<User>.Update
                .Set(u => u.FirstName, firstName)
                .Set(u => u.LastName, lastName)
                .Set(u => u.PhoneNumber, phoneNumber)
                .Set(u => u.Gender, gender);

            await _context.Users.UpdateOneAsync(u => u.Id == userId, update);
        }

        public async Task<bool> ChangePasswordAsync(string userId, string currentPassword, string newPassword)
        {
            var user = await GetUserByIdAsync(userId);
            if (user == null || !await ValidatePasswordAsync(user, currentPassword))
            {
                return false;
            }

            var hashedNewPassword = HashPassword(newPassword);
            var update = Builders<User>.Update.Set(u => u.PasswordHash, hashedNewPassword);
            await _context.Users.UpdateOneAsync(u => u.Id == userId, update);
            
            return true;
        }
    }
}