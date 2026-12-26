using Microsoft.AspNetCore.Mvc;
using SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Controllers;
using SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Data;

namespace NurseAppointment.Tests
{
    public class ReceptionistControllerTests
    {
        private DatabaseContext _db = null!;
        private ReceptionistController _controller = null!;

        [SetUp]
        public void Setup()
        {
            _db = TestDatabase.Create();
            _controller = new ReceptionistController(_db).WithSession(role: "Receptionist");
        }

        [TearDown]
        public void TearDown()
        {
            _controller.Dispose();
            _db.Dispose();
        }

        [Test]
        public async Task Dashboard_NotLoggedIn_RedirectsToLogin()
        {
            _controller.WithSession();

            var result = await _controller.Dashboard() as RedirectToActionResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.ActionName, Is.EqualTo("Login"));
            Assert.That(result.ControllerName, Is.EqualTo("Account"));
        }

        [Test]
        public async Task Dashboard_ShowsCorrectCounts()
        {
            var today = DateTime.UtcNow.Date;
            var patient = _db.AddPatient();
            var doctor = _db.AddDoctor();
            _db.AddDoctor(isActive: false);
            _db.AddAppointment(patient, doctor, "Pending");
            _db.AddAppointment(patient, doctor, "Approved", today);
            _db.AddAppointment(patient, doctor, "Cancelled", today);

            var result = await _controller.Dashboard() as ViewResult;

            var dashboard = (ReceptionistDashboardVm)result!.Model!;
            Assert.That(dashboard.IncomingCount, Is.EqualTo(1));
            Assert.That(dashboard.CheckedInTodayCount, Is.EqualTo(1), "Cancelled visits should not be counted");
            Assert.That(dashboard.AvailableDoctorsCount, Is.EqualTo(1));
            Assert.That(dashboard.Queue, Has.Count.EqualTo(3));
        }

        [Test]
        public async Task CreateAppointment_SavesAppointment()
        {
            var patient = _db.AddPatient();
            var doctor = _db.AddDoctor();

            await _controller.CreateAppointment(new ReceptionistAppointmentInputVm
            {
                PtId = patient.pt_id,
                DocId = doctor.DocId,
                AppointmentDate = new DateTime(2027, 2, 1),
                AppointmentTime = "13:15",
                Reason = "Fever",
                Status = "Approved"
            });

            var saved = _db.Appointment.Single();
            Assert.That(saved.PtId, Is.EqualTo(patient.pt_id));
            Assert.That(saved.AppTime, Is.EqualTo(new TimeSpan(13, 15, 0)));
            Assert.That(saved.AppStatus, Is.EqualTo("Approved"));
        }

        [Test]
        public async Task CancelAppointment_SetsStatusToCancelled()
        {
            var appointment = _db.AddAppointment(_db.AddPatient(), _db.AddDoctor());

            await _controller.CancelAppointment(appointment.AppId, null);

            Assert.That(_db.Appointment.Single().AppStatus, Is.EqualTo("Cancelled"));
        }

        [Test]
        public async Task RegisterWalkInPatient_SavesPatient()
        {
            await _controller.RegisterWalkInPatient(new ReceptionistPatientInputVm { FirstName = " Maria ", LastName = "Santos" });

            Assert.That(_db.Patient.Single().pt_fname, Is.EqualTo("Maria"));
        }

        [Test]
        public async Task Consultations_HidesConfidentialDiagnosis()
        {
            var appointment = _db.AddAppointment(_db.AddPatient(), _db.AddDoctor());
            _db.AddConsultation(appointment, isConfidential: true);

            var result = await _controller.Consultations() as ViewResult;

            var records = (List<ReceptionistConsultationRowVm>)result!.Model!;
            Assert.That(records.Single().Summary, Is.EqualTo("Confidential Medical Note"));
        }
    }
}
