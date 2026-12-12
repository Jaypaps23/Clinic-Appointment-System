using MongoDB.Bson.Serialization.Attributes;

namespace SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Models
{
    [BsonIgnoreExtraElements] //ignores oten ID in mongodb
    public class LoginViewModel
    {
        
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
