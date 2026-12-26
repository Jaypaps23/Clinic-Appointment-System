using System.ComponentModel.DataAnnotations;

namespace SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Models
{
    public class Doctor
    {
        [Key]
        public int DocId { get; set; }
        public int StaffId { get; set; }
        public string DocSpec { get; set; } = string.Empty;
        public bool DocIsActive { get; set; } = true;
    }
}