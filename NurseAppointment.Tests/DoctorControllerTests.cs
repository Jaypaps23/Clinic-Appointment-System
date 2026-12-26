using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Controllers;
using SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Data;

namespace NurseAppointment.Tests
{
    public class DoctorControllerTests
    {
        private DatabaseContext _db = null!;
        private DoctorController _controller = null!;

        [SetUp]
        public void Setup()
        {
            _db = TestDatabase.Create();
            _controller = new DoctorController(_db).WithSession(role: "Admin");
        }

        [TearDown]
        public void TearDown()
        {
            _controller.Dispose();
            _db.Dispose();
        }

        [Test]
        public async Task Index_NotLoggedIn_RedirectsToLogin()
        {
            _controller.WithSession();

            var result = await _controller.Index() as RedirectToActionResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.ActionName, Is.EqualTo("Login"));
            Assert.That(result.ControllerName, Is.EqualTo("Account"));
        }

        [Test]
        public async Task Create_SavesDoctorAndStaffRecord()
        {
            await _controller.Create(new DoctorCreateVm { StaffFname = " Ana ", StaffLname = "Cruz", DocSpec = "Pediatrics" });

            var staff = _db.ClinicStaff.Single();
            var doctor = _db.Doctor.Single();
            Assert.That(staff.StaffFname, Is.EqualTo("Ana"));
            Assert.That(staff.StaffRole, Is.EqualTo("Doctor"));
            Assert.That(doctor.StaffId, Is.EqualTo(staff.StaffId));
            Assert.That(doctor.DocSpec, Is.EqualTo("Pediatrics"));
        }

        [Test]
        public async Task Edit_UpdatesNameAndSpecialization()
        {
            var doctor = _db.AddDoctor();

            await _controller.Edit(new DoctorEditVm { DocId = doctor.DocId, StaffFname = "Liza", StaffLname = "Cruz", DocSpec = "Cardiology" });

            Assert.That(_db.ClinicStaff.Single().StaffFname, Is.EqualTo("Liza"));
            Assert.That(_db.Doctor.Single().DocSpec, Is.EqualTo("Cardiology"));
        }

        [TestCase(true, false)]
        [TestCase(false, true)]
        public async Task ToggleStatus_SwitchesActiveStatus(bool before, bool after)
        {
            var doctor = _db.AddDoctor(isActive: before);

            await _controller.ToggleStatus(doctor.DocId);

            Assert.That(_db.Doctor.Single().DocIsActive, Is.EqualTo(after));
        }

        [Test]
        public async Task Delete_RemovesDoctorAndLinkedRecords()
        {
            var doctor = _db.AddDoctor();
            _db.AddConsultation(_db.AddAppointment(_db.AddPatient(), doctor));

            await _controller.Delete(doctor.DocId);

            Assert.That(_db.Doctor.Count(), Is.EqualTo(0));
            Assert.That(_db.Appointment.Count(), Is.EqualTo(0));
            Assert.That(_db.ConsultationRecord.Count(), Is.EqualTo(0));
            Assert.That(_db.Patient.Count(), Is.EqualTo(1), "The patient should be kept");
        }

        [Test]
        public async Task MyAppointments_ShowsOnlyOwnAppointments()
        {
            var me = _db.AddDoctor();
            var otherDoctor = _db.AddDoctor("Ben", "Lim");
            _db.AddAppointment(_db.AddPatient("Juan", "Reyes"), me);
            _db.AddAppointment(_db.AddPatient("Maria", "Santos"), otherDoctor);
            _controller.HttpContext.Session.SetInt32("DocId", me.DocId);

            var result = await _controller.MyAppointments() as ViewResult;

            var page = (DoctorAppointmentsPageVm)result!.Model!;
            Assert.That(page.Appointments, Has.Count.EqualTo(1));
            Assert.That(page.Appointments[0].PatientName, Is.EqualTo("Juan Reyes"));
        }

        [TestCase("Completed", "Completed")]
        [TestCase("Not a status", "Pending")]
        public async Task UpdateAppointmentStatus_OnlyAcceptsValidStatus(string newStatus, string expected)
        {
            var doctor = _db.AddDoctor();
            var appointment = _db.AddAppointment(_db.AddPatient(), doctor);
            _controller.HttpContext.Session.SetInt32("DocId", doctor.DocId);

            await _controller.UpdateAppointmentStatus(appointment.AppId, newStatus);

            Assert.That(_db.Appointment.Single().AppStatus, Is.EqualTo(expected));
        }

        [Test]
        public async Task UpdateAppointmentStatus_OtherDoctorsAppointment_IsNotChanged()
        {
            var me = _db.AddDoctor();
            var appointment = _db.AddAppointment(_db.AddPatient(), _db.AddDoctor("Ben", "Lim"));
            _controller.HttpContext.Session.SetInt32("DocId", me.DocId);

            await _controller.UpdateAppointmentStatus(appointment.AppId, "Cancelled");

            Assert.That(_db.Appointment.Single().AppStatus, Is.EqualTo("Pending"));
        }
    }
}
