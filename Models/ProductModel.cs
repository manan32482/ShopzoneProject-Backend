
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace WebApplication1.Models
{
    public class ProductModel
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public ObjectId Id { get; set; } // MongoDB ka auto-generated _id

        [BsonElement("id")] // Changed from "id" to "productId"
        public string? ProductId { get; set; } // Manual product ID

        [BsonElement("name")]
        public string? Name { get; set; }

        [BsonElement("image")] // Changed from "image" to "imageUrl"
        public string? ImageUrl { get; set; } // Product image URL
    }
}

