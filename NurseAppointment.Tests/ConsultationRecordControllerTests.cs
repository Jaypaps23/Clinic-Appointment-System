using Microsoft.AspNetCore.Mvc;
using SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Controllers;
using SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Data;

namespace NurseAppointment.Tests
{
    public class ConsultationRecordControllerTests
    {
        private DatabaseContext _db = null!;
        private ConsultationRecordController _controller = null!;

        [SetUp]
        public void Setup()
        {
            _db = TestDatabase.Create();
            _controller = new ConsultationRecordController(_db).WithSession(role: "Admin");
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
        public async Task Create_CopiesPatientAndDoctorFromAppointment()
        {
            var appointment = _db.AddAppointment(_db.AddPatient(), _db.AddDoctor());

            await _controller.Create(new ConsultationSaveVm { AppId = appointment.AppId, ConsDiagnosis = " Flu ", ConsTreatmentCosts = 500 });

            var saved = _db.ConsultationRecord.Single();
            Assert.That(saved.PtId, Is.EqualTo(appointment.PtId));
            Assert.That(saved.DocId, Is.EqualTo(appointment.DocId));
            Assert.That(saved.ConsDiagnosis, Is.EqualTo("Flu"));
            Assert.That(saved.ConsTreatmentCosts, Is.EqualTo(500));
        }

        [Test]
        public async Task Create_NegativeCost_IsSavedAsZero()
        {
            var appointment = _db.AddAppointment(_db.AddPatient(), _db.AddDoctor());

            await _controller.Create(new ConsultationSaveVm { AppId = appointment.AppId, ConsTreatmentCosts = -100 });

            Assert.That(_db.ConsultationRecord.Single().ConsTreatmentCosts, Is.EqualTo(0));
        }

        [Test]
        public async Task Create_UnknownAppointment_DoesNotSaveRecord()
        {
            await _controller.Create(new ConsultationSaveVm { AppId = 999 });

            Assert.That(_db.ConsultationRecord.Count(), Is.EqualTo(0));
        }

        [TestCase("Admin", "Index")]
        [TestCase("Doctor", "DoctorRecords")]
        public async Task Create_ReturnsToPageForRole(string role, string expectedPage)
        {
            _controller.WithSession(role);
            var appointment = _db.AddAppointment(_db.AddPatient(), _db.AddDoctor());

            var result = await _controller.Create(new ConsultationSaveVm { AppId = appointment.AppId }) as RedirectToActionResult;

            Assert.That(result!.ActionName, Is.EqualTo(expectedPage));
        }

        [Test]
        public async Task Edit_UpdatesDiagnosis()
        {
            var record = _db.AddConsultation(_db.AddAppointment(_db.AddPatient(), _db.AddDoctor()));

            await _controller.Edit(new ConsultationSaveVm { ConsId = record.ConsId, AppId = record.AppId, ConsDiagnosis = "Dengue" });

            Assert.That(_db.ConsultationRecord.Single().ConsDiagnosis, Is.EqualTo("Dengue"));
        }

        [Test]
        public async Task Delete_RemovesRecord()
        {
            var record = _db.AddConsultation(_db.AddAppointment(_db.AddPatient(), _db.AddDoctor()));

            await _controller.Delete(record.ConsId);

            Assert.That(_db.ConsultationRecord.Count(), Is.EqualTo(0));
        }
    }
}
