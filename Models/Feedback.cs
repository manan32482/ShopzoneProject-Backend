//using MongoDB.Bson.Serialization.Attributes;
//using MongoDB.Bson;

//namespace WebApplication1.Models
//{
//    public class Feedback
//    {
//        [BsonId]
//        [BsonRepresentation(BsonType.ObjectId)]
//        public string? Id { get; set; }

//        [BsonElement("Type")]
//        public string ?Type { get; set; } // e.g., "Page Error" or "Suggestions"

//        [BsonElement("Message")]
//        public string? Message { get; set; }

//        [BsonElement("CreatedAt")]
//        public DateTime? CreatedAt { get; set; } = DateTime.UtcNow;
//    }
//}
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;

namespace WebApplication1.Models
{
    public class Feedback
    {
        
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? UserId { get; set; }
        [BsonElement("email")]
        public string? Email { get; set; }
        [BsonElement("Type")]
        public string? Type { get; set; }

        [BsonElement("Message")]
        public string? Message { get; set; }
        [BsonElement("CreatedAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    }
}