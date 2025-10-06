using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MyMvcApp.Models
{
    public class Product
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = string.Empty;

        [BsonElement("title")]
        public string Title { get; set; } = string.Empty;

        [BsonElement("description")]
        public string Description { get; set; } = string.Empty;

        [BsonElement("price")]
        public decimal Price { get; set; }

        [BsonElement("discountedPrice")]
        public decimal? DiscountedPrice { get; set; }

        [BsonElement("category")]
        public string Category { get; set; } = string.Empty;

        [BsonElement("categoryId")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? CategoryId { get; set; }

        [BsonElement("image")]
        public string Image { get; set; } = string.Empty;

        [BsonElement("images")]
        public List<string> Images { get; set; } = new List<string>();

        [BsonElement("rating")]
        public ProductRating Rating { get; set; } = new ProductRating();

        [BsonElement("stock")]
        public int Stock { get; set; }

        [BsonElement("brand")]
        public string Brand { get; set; } = string.Empty;

        [BsonElement("sku")]
        public string SKU { get; set; } = string.Empty;

        [BsonElement("tags")]
        public List<string> Tags { get; set; } = new List<string>();

        [BsonElement("isActive")]
        public bool IsActive { get; set; } = true;

        [BsonElement("createdAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [BsonElement("updatedAt")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }

    public class ProductRating
    {
        [BsonElement("rate")]
        public double Rate { get; set; }

        [BsonElement("count")]
        public int Count { get; set; }
    }
}