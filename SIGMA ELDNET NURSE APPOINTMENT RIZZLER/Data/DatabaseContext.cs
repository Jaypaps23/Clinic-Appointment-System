using Microsoft.EntityFrameworkCore;
using SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Models;
using System.Security.Principal;

namespace SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Data
{
    public class DatabaseContext(DbContextOptions<DatabaseContext> options) : DbContext(options)
    {

        public DbSet<Accounts> Accounts => Set<Accounts>();
        public DbSet<ClinicStaff> ClinicStaff => Set<ClinicStaff>();
        public DbSet<Doctor> Doctor => Set<Doctor>();
        public DbSet<Patient> Patient => Set<Patient>();
        public DbSet<Appointment> Appointment => Set<Appointment>();
        public DbSet<ConsultationRecord> ConsultationRecord => Set<ConsultationRecord>();
        public DbSet<DoctorSchedule> DoctorSchedule => Set<DoctorSchedule>();
    }
}
