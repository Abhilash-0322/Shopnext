# ECommerce Store - ASP.NET Core MVC Application

A complete ecommerce web application built with ASP.NET Core MVC and MongoDB.

## Features

### Core Functionality
- **Product Management**: Browse, search, filter, and view detailed product information
- **User Authentication**: User registration, login, logout with role-based authorization
- **Shopping Cart**: Add/remove items, update quantities, persistent cart across sessions
- **Order Management**: Complete checkout process, order history, order status tracking
- **Admin Panel**: Comprehensive admin interface for managing products, orders, and users

### Technical Features
- **MongoDB Integration**: NoSQL database for flexible data storage
- **External API Integration**: Products populated from FakeStore API
- **Responsive Design**: Bootstrap-based UI that works on all devices
- **Session Management**: Persistent shopping cart with user login integration
- **Role-based Security**: Customer and Admin roles with appropriate access controls

## Models

### Product
- Title, Description, Price, Category, Images
- Stock management, Ratings, Brand, SKU
- Tags and search optimization

### User
- Authentication with password hashing
- Multiple shipping addresses
- Role-based access (Customer/Admin)

### Order
- Complete order lifecycle management
- Order status tracking
- Payment status management
- Detailed order items and pricing

### Cart
- Session-based and user-based cart persistence
- Automatic cart merging on login

## Controllers

- **HomeController**: Landing page with featured products
- **ProductsController**: Product listing, details, search, filtering
- **AccountController**: User authentication and profile management
- **CartController**: Shopping cart operations
- **CheckoutController**: Order placement and confirmation
- **OrdersController**: Order history and details
- **AdminController**: Admin panel for managing all aspects
- **SeedController**: Database initialization with sample data

## Getting Started

### Prerequisites
- .NET 8.0 SDK
- MongoDB (local installation or MongoDB Atlas)

### Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/yourusername/ecomm-dot-net-mvc.git
   cd ecomm-dot-net-mvc
   ```

2. **Configure MongoDB**
   - Copy `MyMvcApp/appsettings.template.json` to `MyMvcApp/appsettings.json`
   - Update the MongoDB connection string in `appsettings.json`:
   ```json
   {
     "MongoDB": {
       "ConnectionString": "mongodb://localhost:27017",
       "DatabaseName": "EcommerceDb"
     }
   }
   ```
   
   **For MongoDB Atlas (Cloud):**
   ```json
   {
     "MongoDB": {
       "ConnectionString": "mongodb+srv://username:password@cluster.mongodb.net/?retryWrites=true&w=majority",
       "DatabaseName": "EcommerceDb"
     }
   }
   ```

3. **Install Dependencies**
   ```bash
   cd MyMvcApp
   dotnet restore
   ```

4. **Build the Application**
   ```bash
   dotnet build
   ```

5. **Run the Application**
   ```bash
   dotnet run --urls "http://localhost:5000"
   ```

6. **Initialize Database**
   - Navigate to `http://localhost:5000/Seed` in your browser
   - Click "Seed Database" to populate with sample data
   - This creates 100+ products, categories, and a default admin user

### Default Admin Account
After seeding the database:
- **Email**: admin@ecommerce.com
- **Password**: Admin123!

## API Integration

The application integrates with [FakeStore API](https://fakestoreapi.com/) to populate sample products:
- Electronics
- Jewelry
- Men's Clothing
- Women's Clothing

## Project Structure

```
MyMvcApp/
├── Controllers/        # MVC Controllers
├── Models/            # Data models and view models
├── Views/             # Razor views
├── Services/          # Business logic services
├── Data/              # Database context
├── Configuration/     # Configuration classes
└── wwwroot/          # Static files (CSS, JS, images)
```

## Technologies Used

- **Backend**: ASP.NET Core MVC 8.0
- **Database**: MongoDB with MongoDB.Driver
- **Frontend**: Bootstrap 5, Bootstrap Icons
- **Authentication**: ASP.NET Core Identity (Cookie-based)
- **External API**: FakeStore API for sample data

## Features in Detail

### Customer Features
- Browse products by category
- Search and filter products
- Add items to shopping cart
- Secure checkout process
- Order history and tracking
- User profile management

### Admin Features
- Product management (CRUD operations)
- Category management
- Order management and status updates
- User management
- Dashboard with key metrics

### Shopping Cart
- Persistent across browser sessions
- Automatic merge when user logs in
- Real-time updates
- Quantity management

### Security
- Password hashing
- Role-based authorization
- Anti-forgery tokens
- Secure authentication cookies

## Future Enhancements

- Payment gateway integration
- Email notifications
- Product reviews and ratings
- Inventory management
- Multiple payment methods
- Order tracking with shipping integration
- Advanced search with Elasticsearch
- Product recommendations
- Wishlist functionality
- Multi-language support

## Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Test thoroughly
5. Submit a pull request

## License

This project is licensed under the MIT License.