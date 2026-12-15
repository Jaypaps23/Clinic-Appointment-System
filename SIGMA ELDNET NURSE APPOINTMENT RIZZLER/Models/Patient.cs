using System.ComponentModel.DataAnnotations;

namespace SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Models
{
    public class Patient
    {
        [Key]
        public int pt_id { get; set; }
        public string pt_fname { get; set; } = string.Empty;
        public string pt_lname { get; set; } = string.Empty;
        public DateTime pt_birthday { get; set; }
        public string pt_gender { get; set; } = string.Empty;
        public string pt_contact_number { get; set; } = string.Empty;
        public string pt_email { get; set; } = string.Empty;
        public string pt_address { get; set; } = string.Empty;
    }
}