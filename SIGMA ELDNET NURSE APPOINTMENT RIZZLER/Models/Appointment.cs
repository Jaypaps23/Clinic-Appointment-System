using System.ComponentModel.DataAnnotations;

namespace SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Models
{
    public class Appointment
    {
        [Key]
        public int AppId { get; set; }
        public int PtId { get; set; }
        public int DocId { get; set; }
        public int StaffId { get; set; }
        public DateTime AppDate { get; set; }
        public TimeSpan AppTime { get; set; }
        public string AppReason { get; set; } = string.Empty;
        public string AppStatus { get; set; } = string.Empty;
        public DateTime AppDateCreated { get; set; }
        public DateTime AppDateUpdated { get; set; }
    }
}