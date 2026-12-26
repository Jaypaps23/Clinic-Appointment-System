using System.ComponentModel.DataAnnotations;

namespace SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Models
{
    public class ClinicStaff
    {
        [Key]
        public int StaffId { get; set; }
        public string StaffFname { get; set; } = string.Empty;
        public string StaffLname { get; set; } = string.Empty;
        public string StaffRole { get; set; } = string.Empty;
        public string? StaffEmail { get; set; }
        public string? StaffContactNumber { get; set; }
    }
}