using Microsoft.AspNetCore.Authentication.Cookies;
using MyMvcApp.Configuration;
using MyMvcApp.Data;
using MyMvcApp.Services;

var builder = WebApplication.CreateBuilder(args);

// Configure settings with environment variable override for production
builder.Services.Configure<MongoDbSettings>(options =>
{
    var connectionString = Environment.GetEnvironmentVariable("MONGODB_CONNECTION_STRING") 
                          ?? builder.Configuration.GetSection("MongoDB:ConnectionString").Value;
    var databaseName = Environment.GetEnvironmentVariable("MONGODB_DATABASE_NAME") 
                      ?? builder.Configuration.GetSection("MongoDB:DatabaseName").Value;
    
    options.ConnectionString = connectionString;
    options.DatabaseName = databaseName;
});

builder.Services.Configure<ProductApiSettings>(
    builder.Configuration.GetSection("ProductApi"));

// Add MongoDB context
builder.Services.AddSingleton<MongoDbContext>();

// Add services
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IProductApiService, ProductApiService>();

// Add HttpClient for API calls
builder.Services.AddHttpClient();

// Add authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
        options.SlidingExpiration = true;
    });

// Add session support
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Add MVC
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Auto-seed database in development if empty
if (app.Environment.IsDevelopment())
{
    using (var scope = app.Services.CreateScope())
    {
        var productService = scope.ServiceProvider.GetRequiredService<IProductService>();
        var productApiService = scope.ServiceProvider.GetRequiredService<IProductApiService>();
        var userService = scope.ServiceProvider.GetRequiredService<IUserService>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        
        try
        {
            var products = await productService.GetAllProductsAsync();
            if (!products.Any())
            {
                logger.LogInformation("No products found in database. Auto-seeding in development mode...");
                await productApiService.SeedDatabaseAsync();
                logger.LogInformation("Auto-seeding completed successfully.");
            }
            else
            {
                // Even if products exist, ensure admin user exists
                await userService.EnsureAdminUserAsync();
            }
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Auto-seeding failed, but application will continue");
        }
    }
}

app.Run();
