//namespace WebApplication1.Models
//{
//    public class ImageModel
//    {
//        public int Id { get; set; }               // Unique identifier for each image

//        public string?ImageUrl { get; set; }      // URL of the image

//        public string? Description { get; set; }    // Optional description of the image

//    }
//}
//}
//using MongoDB.Bson;
//using MongoDB.Bson.Serialization.Attributes;

//namespace WebApplication1.Models
//{
//    [BsonIgnoreExtraElements]
//    public class ImageModel
//    {

//        public string? Id { get; set; }
//        public string? Name { get; set; }
//        public string ?Url { get; set; }
//    }
//}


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
        [BsonElement("id")]
        public string? ImageId { get; set; }

        [BsonElement("name")]
        public string? Name { get; set; }

        [BsonElement("image")]
        public string? Url { get; set; }
        

    }

}

