using System.ComponentModel.DataAnnotations;

namespace SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Models
{
    public class Appointment
    {
        public int App_id { get; set; }
        public int Pt_id { get; set; }
        public int Doc_id { get; set; }
        public int Staff_id { get; set; }
        public DateTime App_date { get; set; }
        public TimeSpan App_time { get; set; }
        public string App_reason { get; set; } = string.Empty;
        public string App_status { get; set; } = string.Empty;
        public DateTime App_date_created { get; set; }
        public DateTime App_date_updated { get; set; }
    }
}