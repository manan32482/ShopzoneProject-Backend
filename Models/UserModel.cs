using MongoDB.Bson;

using MongoDB.Bson.Serialization.Attributes;

namespace WebApplication1.Models
{
    [BsonIgnoreExtraElements]
    public class UserModel
    {
   
            [BsonId]
            [BsonRepresentation(BsonType.ObjectId)]
            public string? UserId { get; set; }
            [BsonElement("name")]
            public string? UserName { get; set; }
            
            [BsonElement("password")]
            public string? Password { get; set; }
            [BsonElement("email")]
            public string? Email { get; set; }
            [BsonElement("status")]
            public string? Status { get; set; }
            [BsonElement("phone_number")]
            public string? PhoneNumber { get; set; }

            [BsonElement("role")]
            public string? Role { get; set; }
            [BsonElement("image")]
            public string? Image { get; set; }
        public string? AccessToken { get; set; }
        public string? RefreshToken { get; set; }
     //   public string ?ResetToken { get; set; }
       // public DateTime? ResetTokenExpiry { get; set; }


    }

}

