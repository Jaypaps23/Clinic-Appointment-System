using System.ComponentModel.DataAnnotations;

namespace SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Models
{
    public class DoctorSchedule
    {
        [Key]
        public int SchedId { get; set; }
        public int DocId { get; set; }
        public string SchedDayOfWeek { get; set; } = string.Empty;
        public TimeSpan SchedStartTime { get; set; }
        public TimeSpan SchedEndTime { get; set; }
        public bool SchedIsAvailable { get; set; }
    }
}