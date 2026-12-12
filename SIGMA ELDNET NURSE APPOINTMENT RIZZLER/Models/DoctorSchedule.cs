using System.ComponentModel.DataAnnotations;

namespace SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Models
{
    public class DoctorSchedule
    {
        public int Sched_id { get; set; }
        public int Doc_id { get; set; }
        public string Sched_day_of_week { get; set; } = string.Empty;
        public TimeSpan Sched_start_time { get; set; }
        public TimeSpan Sched_end_time { get; set; }
        public bool Sched_is_available { get; set; }
    }
}