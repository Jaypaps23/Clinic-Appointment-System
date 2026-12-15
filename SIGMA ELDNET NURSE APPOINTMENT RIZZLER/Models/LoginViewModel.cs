

using System.ComponentModel.DataAnnotations;

namespace SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Models
{
     //ignores oten ID in mongodb
    public class LoginViewModel
    {
        [Key]
        public int AccountId { get; set; }

        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
