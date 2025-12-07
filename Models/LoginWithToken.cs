using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace WebApplication1.Models
{
    public class LoginWithToken
    {
    
        public string? UserId { get; set; }
       
        public string? UserName { get; set; }

        public string? Password { get; set; }
        
        public string? Email { get; set; }
        
        public string? Status { get; set; }
       
        public string? PhoneNumber { get; set; }

        public string? Role { get; set; }

        public string? Image { get; set; }
        public string? AcessToken { get; set; }
        public string? RefreshToken { get; set; }


    }

}
