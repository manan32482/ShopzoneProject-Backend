using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace WebApplication1.Models
{
    public class CartModel
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [BsonElement("email")]
        public string? Email { get; set; }

        [BsonElement("productName")]
        public string? ProductName { get; set; }

        [BsonElement("price")]
        public decimal? Price { get; set; }

        [BsonElement("deliveryCharges")]
        public decimal? DeliveryCharges { get; set; }

        [BsonElement("productImage")]
        public string? ProductImage { get; set; }

        [BsonElement("addedDate")]
        public DateTime AddedDate { get; set; }
    }
}
