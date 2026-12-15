using System.Collections.Generic;

namespace SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Models
{
    public class AdminDoctorsViewModel
    {
        public List<Doctor> Doctors { get; set; } = new();
        public List<DoctorSchedule> Schedules { get; set; } = new();
    }
}
