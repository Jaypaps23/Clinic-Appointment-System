using SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Data;
using SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Models;

namespace NurseAppointment.Tests
{
    // Shortcuts for adding sample records to the temporary test database.
    public static class TestData
    {
        public static ClinicStaff AddStaff(this DatabaseContext db, string firstName, string lastName, string role)
        {
            var staff = new ClinicStaff
            {
                StaffFname = firstName,
                StaffLname = lastName,
                StaffRole = role,
                StaffEmail = "staff@example.com",
                StaffContactNumber = "0917-000-0000"
            };
            db.ClinicStaff.Add(staff);
            db.SaveChanges();
            return staff;
        }

        public static Doctor AddDoctor(this DatabaseContext db, string firstName = "Ana", string lastName = "Cruz", bool isActive = true)
        {
            var staff = db.AddStaff(firstName, lastName, "Doctor");
            var doctor = new Doctor { StaffId = staff.StaffId, DocSpec = "Pediatrics", DocIsActive = isActive };
            db.Doctor.Add(doctor);
            db.SaveChanges();
            return doctor;
        }

        public static Patient AddPatient(this DatabaseContext db, string firstName = "Juan", string lastName = "Reyes")
        {
            var patient = new Patient
            {
                pt_fname = firstName,
                pt_lname = lastName,
                pt_birthday = new DateTime(2000, 1, 15, 0, 0, 0, DateTimeKind.Utc)
            };
            db.Patient.Add(patient);
            db.SaveChanges();
            return patient;
        }

        public static Appointment AddAppointment(this DatabaseContext db, Patient patient, Doctor doctor,
            string status = "Pending", DateTime? date = null)
        {
            var appointment = new Appointment
            {
                PtId = patient.pt_id,
                DocId = doctor.DocId,
                StaffId = doctor.StaffId,
                AppDate = date ?? new DateTime(2027, 1, 15, 0, 0, 0, DateTimeKind.Utc),
                AppTime = new TimeSpan(9, 0, 0),
                AppReason = "Check-up",
                AppStatus = status
            };
            db.Appointment.Add(appointment);
            db.SaveChanges();
            return appointment;
        }

        public static ConsultationRecord AddConsultation(this DatabaseContext db, Appointment appointment, bool isConfidential = false)
        {
            var record = new ConsultationRecord
            {
                AppId = appointment.AppId,
                PtId = appointment.PtId,
                DocId = appointment.DocId,
                ConsDate = appointment.AppDate,
                ConsSymptoms = "Fever",
                ConsDiagnosis = "Flu",
                ConsIsConfidential = isConfidential
            };
            db.ConsultationRecord.Add(record);
            db.SaveChanges();
            return record;
        }
    }
}
