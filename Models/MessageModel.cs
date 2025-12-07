// Models/Message.cs
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace WebApplication1.Models
{
    public class Message
    {
        [BsonId]
        public ObjectId Id { get; set; }
        public string ?SenderId { get; set; }
        public string ?ReceiverId { get; set; }
        public string? Content { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public bool IsRead { get; set; } = false; // To track if the message is read
    }
}
