using Microsoft.AspNetCore.Mvc;
using SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Controllers;
using SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Data;

namespace NurseAppointment.Tests
{
    public class AdminDashboardTests
    {
        private DatabaseContext _db = null!;
        private AdminController _controller = null!;

        [SetUp]
        public void Setup()
        {
            _db = TestDatabase.Create();
            _controller = new AdminController(_db).WithSession(role: "Admin");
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

        private async Task<AdminDashboardVm> OpenDashboard()
        {
            var result = await _controller.Dashboard() as ViewResult;
            Assert.That(result, Is.Not.Null);
            Assert.That(result!.ViewName, Does.EndWith("AdminMas/Admin.cshtml"));
            return (AdminDashboardVm)result.Model!;
        }

        [Test]
        public async Task Dashboard_EmptyDatabase_ShowsZeros()
        {
            var dashboard = await OpenDashboard();

            Assert.That(dashboard.TotalPatients, Is.EqualTo(0));
            Assert.That(dashboard.ActiveDoctors, Is.EqualTo(0));
            Assert.That(dashboard.RecentAppointments, Is.Empty);
        }

        [Test]
        public async Task Dashboard_CountsPatientsDoctorsAndRecords()
        {
            var patient = _db.AddPatient();
            _db.AddPatient();
            var doctor = _db.AddDoctor();
            _db.AddDoctor(isActive: false);
            _db.AddConsultation(_db.AddAppointment(patient, doctor));

            var dashboard = await OpenDashboard();

            Assert.That(dashboard.TotalPatients, Is.EqualTo(2));
            Assert.That(dashboard.ActiveDoctors, Is.EqualTo(1), "Inactive doctors should not be counted");
            Assert.That(dashboard.TotalConsultationRecords, Is.EqualTo(1));
        }

        [Test]
        public async Task Dashboard_CountsAppointmentsByStatus()
        {
            var patient = _db.AddPatient();
            var doctor = _db.AddDoctor();
            foreach (var status in new[] { "Pending", "Pending", "Approved", "Scheduled", "Completed", "Cancelled" })
            {
                _db.AddAppointment(patient, doctor, status);
            }

            var dashboard = await OpenDashboard();

            Assert.That(dashboard.PendingCount, Is.EqualTo(2));
            Assert.That(dashboard.ApprovedCount, Is.EqualTo(2), "Approved also includes Scheduled");
            Assert.That(dashboard.CompletedCount, Is.EqualTo(1));
            Assert.That(dashboard.CancelledCount, Is.EqualTo(1));
        }

        [Test]
        public async Task Dashboard_ShowsFiveNewestAppointments()
        {
            var doctor = _db.AddDoctor("Ana", "Cruz");
            for (var i = 1; i <= 6; i++)
            {
                _db.AddAppointment(_db.AddPatient("Patient", i.ToString()), doctor);
            }

            var dashboard = await OpenDashboard();

            Assert.That(dashboard.RecentAppointments, Has.Count.EqualTo(5));
            Assert.That(dashboard.RecentAppointments[0].PatientName, Is.EqualTo("Patient 6"));
            Assert.That(dashboard.RecentAppointments[0].DoctorName, Is.EqualTo("Dr. Ana Cruz"));
        }
    }
}
