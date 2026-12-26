using Microsoft.AspNetCore.Mvc;
using SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Controllers;
using SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Data;
using SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Models;

namespace NurseAppointment.Tests
{
    public class PatientsControllerTests
    {
        private DatabaseContext _db = null!;
        private PatientsController _controller = null!;

        [SetUp]
        public void Setup()
        {
            _db = TestDatabase.Create();
            _controller = new PatientsController(_db).WithSession(role: "Admin");
        }

        [TearDown]
        public void TearDown()
        {
            _controller.Dispose();
            _db.Dispose();
        }

        private static Patient NewPatient(string firstName = "Juan", string lastName = "Dela Cruz") => new()
        {
            pt_fname = firstName,
            pt_lname = lastName,
            pt_birthday = new DateTime(2000, 1, 15, 0, 0, 0, DateTimeKind.Utc),
            pt_gender = "Male"
        };

        private Patient AddPatient()
        {
            var patient = NewPatient();
            _db.Patient.Add(patient);
            _db.SaveChanges();
            return patient;
        }

        private void AddAppointmentFor(Patient patient)
        {
            _db.Appointment.Add(new Appointment
            {
                PtId = patient.pt_id,
                DocId = 1,
                AppDate = new DateTime(2027, 1, 15, 0, 0, 0, DateTimeKind.Utc),
                AppStatus = "Pending"
            });
            _db.SaveChanges();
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
        public async Task Index_LoggedIn_ShowsAllPatients()
        {
            AddPatient();
            AddPatient();

            var result = await _controller.Index() as ViewResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Model, Has.Count.EqualTo(2));
        }

        [Test]
        public async Task Create_SavesPatientWithTrimmedName()
        {
            await _controller.CreateAsync(NewPatient("  Maria ", " Santos  "));

            var saved = _db.Patient.Single();
            Assert.That(saved.pt_fname, Is.EqualTo("Maria"));
            Assert.That(saved.pt_lname, Is.EqualTo("Santos"));
        }

        [Test]
        public async Task Create_NotLoggedIn_DoesNotSavePatient()
        {
            _controller.WithSession();

            await _controller.CreateAsync(NewPatient());

            Assert.That(_db.Patient.Count(), Is.EqualTo(0));
        }

        [Test]
        public async Task Edit_UpdatesExistingPatient()
        {
            var patient = AddPatient();
            var changes = NewPatient("Pedro", "Reyes");
            changes.pt_id = patient.pt_id;

            await _controller.Edit(changes);

            var saved = _db.Patient.Single();
            Assert.That(saved.pt_fname, Is.EqualTo("Pedro"));
            Assert.That(saved.pt_lname, Is.EqualTo("Reyes"));
        }

        [Test]
        public async Task Delete_PatientWithoutRecords_RemovesPatient()
        {
            var patient = AddPatient();

            await _controller.Delete(patient.pt_id);

            Assert.That(_db.Patient.Count(), Is.EqualTo(0));
        }

        [Test]
        public async Task Delete_PatientWithAppointment_IsBlocked()
        {
            var patient = AddPatient();
            AddAppointmentFor(patient);

            await _controller.Delete(patient.pt_id);

            Assert.That(_db.Patient.Count(), Is.EqualTo(1));
            Assert.That(_controller.TempData["Error"], Does.StartWith("Blocked"));
        }

        [Test]
        public async Task Delete_WithForce_RemovesPatientAndAppointments()
        {
            var patient = AddPatient();
            AddAppointmentFor(patient);

            await _controller.Delete(patient.pt_id, force: true);

            Assert.That(_db.Patient.Count(), Is.EqualTo(0));
            Assert.That(_db.Appointment.Count(), Is.EqualTo(0));
        }
    }
}
