using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MyMvcApp.Models
{
    public class Order
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = string.Empty;

        [BsonElement("orderNumber")]
        public string OrderNumber { get; set; } = string.Empty;

        [BsonElement("userId")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string UserId { get; set; } = string.Empty;

        [BsonElement("customerEmail")]
        public string CustomerEmail { get; set; } = string.Empty;

        [BsonElement("items")]
        public List<OrderItem> Items { get; set; } = new List<OrderItem>();

        [BsonElement("shippingAddress")]
        public Address ShippingAddress { get; set; } = new Address();

        [BsonElement("billingAddress")]
        public Address BillingAddress { get; set; } = new Address();

        [BsonElement("subtotal")]
        public decimal Subtotal { get; set; }

        [BsonElement("taxAmount")]
        public decimal TaxAmount { get; set; }

        [BsonElement("shippingAmount")]
        public decimal ShippingAmount { get; set; }

        [BsonElement("discountAmount")]
        public decimal DiscountAmount { get; set; }

        [BsonElement("totalAmount")]
        public decimal TotalAmount { get; set; }

        [BsonElement("status")]
        public OrderStatus Status { get; set; } = OrderStatus.Pending;

        [BsonElement("paymentStatus")]
        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;

        [BsonElement("paymentMethod")]
        public string PaymentMethod { get; set; } = string.Empty;

        [BsonElement("notes")]
        public string Notes { get; set; } = string.Empty;

        [BsonElement("createdAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [BsonElement("updatedAt")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        [BsonElement("shippedAt")]
        public DateTime? ShippedAt { get; set; }

        [BsonElement("deliveredAt")]
        public DateTime? DeliveredAt { get; set; }
    }

    public class OrderItem
    {
        [BsonElement("productId")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ProductId { get; set; } = string.Empty;

        [BsonElement("productTitle")]
        public string ProductTitle { get; set; } = string.Empty;

        [BsonElement("productImage")]
        public string ProductImage { get; set; } = string.Empty;

        [BsonElement("price")]
        public decimal Price { get; set; }

        [BsonElement("quantity")]
        public int Quantity { get; set; }

        [BsonElement("totalPrice")]
        public decimal TotalPrice { get; set; }
    }

    public enum OrderStatus
    {
        Pending,
        Processing,
        Shipped,
        Delivered,
        Cancelled,
        Refunded
    }

    public enum PaymentStatus
    {
        Pending,
        Paid,
        Failed,
        Refunded
    }
}