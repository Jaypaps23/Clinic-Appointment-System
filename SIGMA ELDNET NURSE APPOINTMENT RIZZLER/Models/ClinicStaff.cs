using System.ComponentModel.DataAnnotations;

namespace SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Models
{
    public class ClinicStaff
    {
        public int Staff_id { get; set; }
        public string Staff_fname { get; set; } = string.Empty;
        public string Staff_lname { get; set; } = string.Empty;
        public string Staff_role { get; set; } = string.Empty;
        public string Staff_email { get; set; } = string.Empty;
        public string Staff_password_hash { get; set; } = string.Empty;
        public string Staff_contact_number { get; set; } = string.Empty;
    }
}