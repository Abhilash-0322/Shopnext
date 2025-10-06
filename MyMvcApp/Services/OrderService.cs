using MongoDB.Driver;
using MyMvcApp.Data;
using MyMvcApp.Models;

namespace MyMvcApp.Services
{
    public interface IOrderService
    {
        Task<Order> CreateOrderAsync(Order order);
        Task<Order?> GetOrderByIdAsync(string id);
        Task<Order?> GetOrderByOrderNumberAsync(string orderNumber);
        Task<List<Order>> GetOrdersByUserIdAsync(string userId);
        Task<List<Order>> GetAllOrdersAsync();
        Task UpdateOrderStatusAsync(string id, OrderStatus status);
        Task UpdatePaymentStatusAsync(string id, PaymentStatus paymentStatus);
        Task<string> GenerateOrderNumberAsync();
    }

    public class OrderService : IOrderService
    {
        private readonly MongoDbContext _context;

        public OrderService(MongoDbContext context)
        {
            _context = context;
        }

        public async Task<Order> CreateOrderAsync(Order order)
        {
            order.OrderNumber = await GenerateOrderNumberAsync();
            await _context.Orders.InsertOneAsync(order);
            return order;
        }

        public async Task<Order?> GetOrderByIdAsync(string id)
        {
            return await _context.Orders.Find(o => o.Id == id).FirstOrDefaultAsync();
        }

        public async Task<Order?> GetOrderByOrderNumberAsync(string orderNumber)
        {
            return await _context.Orders.Find(o => o.OrderNumber == orderNumber).FirstOrDefaultAsync();
        }

        public async Task<List<Order>> GetOrdersByUserIdAsync(string userId)
        {
            return await _context.Orders
                .Find(o => o.UserId == userId)
                .SortByDescending(o => o.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<Order>> GetAllOrdersAsync()
        {
            return await _context.Orders
                .Find(_ => true)
                .SortByDescending(o => o.CreatedAt)
                .ToListAsync();
        }

        public async Task UpdateOrderStatusAsync(string id, OrderStatus status)
        {
            var update = Builders<Order>.Update.Set(o => o.Status, status).Set(o => o.UpdatedAt, DateTime.UtcNow);

            if (status == OrderStatus.Shipped)
            {
                update = update.Set(o => o.ShippedAt, DateTime.UtcNow);
            }
            else if (status == OrderStatus.Delivered)
            {
                update = update.Set(o => o.DeliveredAt, DateTime.UtcNow);
            }

            await _context.Orders.UpdateOneAsync(o => o.Id == id, update);
        }

        public async Task UpdatePaymentStatusAsync(string id, PaymentStatus paymentStatus)
        {
            await _context.Orders.UpdateOneAsync(
                o => o.Id == id,
                Builders<Order>.Update.Set(o => o.PaymentStatus, paymentStatus).Set(o => o.UpdatedAt, DateTime.UtcNow)
            );
        }

        public async Task<string> GenerateOrderNumberAsync()
        {
            var lastOrder = await _context.Orders
                .Find(_ => true)
                .SortByDescending(o => o.CreatedAt)
                .FirstOrDefaultAsync();

            var orderNumber = 1;
            if (lastOrder != null && !string.IsNullOrEmpty(lastOrder.OrderNumber))
            {
                var lastNumberPart = lastOrder.OrderNumber.Substring(3); // Remove "ORD" prefix
                if (int.TryParse(lastNumberPart, out var lastNumber))
                {
                    orderNumber = lastNumber + 1;
                }
            }

            return $"ORD{orderNumber:D6}";
        }
    }
}