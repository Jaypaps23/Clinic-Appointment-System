using System.ComponentModel.DataAnnotations;

namespace SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Models
{
    public class Doctor
    {
        public int Doc_id { get; set; } 
        public string Doc_fname { get; set; } = string.Empty;
        public string Doc_lname { get; set; } = string.Empty;
        public string Doc_spec { get; set; } = string.Empty;
        public string Doc_contact_number { get; set; } = string.Empty;
        public string Doc_email { get; set; } = string.Empty;
        public bool Doc_isactive { get; set; }
    }
}